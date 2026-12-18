import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { Session } from '../types';
import { formatSeconds } from '../utils/format';
import {
  ArrowLeftIcon,
  BookOpenIcon,
  CheckCircleIcon,
  ClockIcon,
  EyeIcon,
  PuzzleIcon,
  SparklesIcon,
  TrophyIcon,
  XCircleIcon,
} from '../components/Icons';
import { ErrorAlert, PageLoader } from '../components/ui';

interface Feedback {
  type: 'success' | 'error';
  text: string;
}

export default function PlayPage() {
  const { sessionId } = useParams<{ sessionId: string }>();
  const [session, setSession] = useState<Session | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [answer, setAnswer] = useState('');
  const [feedback, setFeedback] = useState<Feedback | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [revealingHintId, setRevealingHintId] = useState<string | null>(null);
  const [revealedHints, setRevealedHints] = useState<Record<string, string>>({});
  const [storyOpen, setStoryOpen] = useState(true);
  const [now, setNow] = useState(() => Date.now());
  const expiryRequested = useRef(false);

  const loadSession = useCallback(async () => {
    if (!sessionId) return;
    const data = await api.getSession(sessionId);
    setSession(data);
  }, [sessionId]);

  // Initial load
  useEffect(() => {
    if (!sessionId) return;
    let cancelled = false;

    setLoading(true);
    setError('');
    setSession(null);
    setFeedback(null);
    setAnswer('');
    setRevealedHints({});
    setStoryOpen(true);
    expiryRequested.current = false;

    api
      .getSession(sessionId)
      .then((data) => {
        if (!cancelled) setSession(data);
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [sessionId]);

  // Ticking clock
  useEffect(() => {
    const tick = window.setInterval(() => setNow(Date.now()), 1000);
    return () => window.clearInterval(tick);
  }, []);

  // Expire check — refresh session once the deadline passes
  useEffect(() => {
    if (
      session &&
      session.status === 'Active' &&
      session.expiresAt &&
      now >= Date.parse(session.expiresAt) &&
      !expiryRequested.current
    ) {
      expiryRequested.current = true;
      loadSession().catch((err: Error) => setError(err.message));
    }
  }, [session, now, loadSession]);

  const expiresAtMs = useMemo(
    () => (session?.expiresAt ? Date.parse(session.expiresAt) : null),
    [session?.expiresAt],
  );
  const remainingSeconds =
    expiresAtMs !== null ? Math.max(0, Math.floor((expiresAtMs - now) / 1000)) : null;
  const urgent = remainingSeconds !== null && remainingSeconds <= 60;

  async function handleRevealHint(hintId: string) {
    if (!sessionId) return;
    setRevealingHintId(hintId);
    setError('');

    try {
      const hint = await api.revealHint(sessionId, hintId);
      setRevealedHints((current) => ({ ...current, [hintId]: hint.text }));
      await loadSession();
    } catch (err) {
      setFeedback({ type: 'error', text: (err as Error).message });
    } finally {
      setRevealingHintId(null);
    }
  }

  async function handleSubmitAnswer(event: React.FormEvent) {
    event.preventDefault();
    if (!sessionId) return;

    const trimmed = answer.trim();
    if (!trimmed) {
      setFeedback({ type: 'error', text: 'Enter an answer first.' });
      return;
    }

    setSubmitting(true);
    setError('');

    try {
      const result = await api.submitAnswer(sessionId, trimmed);

      if (result.isCorrect) {
        setFeedback({
          type: 'success',
          text: result.sessionCompleted
            ? 'Correct! You escaped the room!'
            : 'Correct! The next puzzle is now unlocked.',
        });
        setAnswer('');
      } else {
        setFeedback({ type: 'error', text: 'Incorrect answer. Check the story and try again.' });
      }

      await loadSession();
    } catch (err) {
      setFeedback({ type: 'error', text: (err as Error).message });
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <PageLoader label="Loading session…" />;
  }

  if (!session) {
    return (
      <div className="mx-auto max-w-2xl px-4 py-16 sm:px-6">
        <ErrorAlert message={error || 'Session not found.'} />
        <Link to="/" className="btn-secondary mt-6 inline-flex">
          <ArrowLeftIcon className="h-4 w-4" />
          Back to catalog
        </Link>
      </div>
    );
  }

  // ---------- Finished ----------
  if (session.status === 'Finished') {
    return (
      <div className="mx-auto max-w-2xl px-4 py-16 sm:px-6">
        <section className="surface relative overflow-hidden p-8 text-center">
          <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(35rem_18rem_at_50%_0%,rgba(52,211,153,0.2),transparent_70%)]" />
          <div className="relative">
            <div className="mx-auto mb-5 flex h-16 w-16 items-center justify-center rounded-2xl bg-emerald-400/15 text-emerald-300 ring-1 ring-emerald-400/30">
              <CheckCircleIcon className="h-8 w-8" />
            </div>
            <p className="text-xs font-semibold uppercase tracking-[0.25em] text-emerald-400">
              Room cleared
            </p>
            <h1 className="mt-2 text-3xl font-bold tracking-tight text-white">
              You escaped {session.gameTitle}!
            </h1>

            <div className="mt-8 grid grid-cols-3 gap-3">
              <div className="rounded-xl border border-white/10 bg-white/5 px-3 py-4">
                <div className="text-2xl font-bold text-emerald-300">{session.score ?? 0}</div>
                <div className="mt-0.5 text-xs text-zinc-400">Score</div>
              </div>
              <div className="rounded-xl border border-white/10 bg-white/5 px-3 py-4">
                <div className="text-2xl font-bold text-white">{session.hintsUsed ?? 0}</div>
                <div className="mt-0.5 text-xs text-zinc-400">Hints used</div>
              </div>
              <div className="rounded-xl border border-white/10 bg-white/5 px-3 py-4">
                <div className="text-2xl font-bold text-white">
                  {formatSeconds(session.completionTimeSeconds ?? 0)}
                </div>
                <div className="mt-0.5 text-xs text-zinc-400">Time</div>
              </div>
            </div>

            <div className="mt-8 flex flex-wrap justify-center gap-3">
              <Link to={`/leaderboard/game/${session.gameId}`} className="btn-secondary">
                <TrophyIcon className="h-4 w-4" />
                Game leaderboard
              </Link>
              <Link to="/" className="btn-primary">
                Back to catalog
              </Link>
            </div>
          </div>
        </section>
      </div>
    );
  }

  // ---------- Expired ----------
  if (session.status === 'Expired') {
    return (
      <div className="mx-auto max-w-2xl px-4 py-16 sm:px-6">
        <section className="surface p-8 text-center">
          <div className="mx-auto mb-5 flex h-16 w-16 items-center justify-center rounded-2xl bg-rose-500/15 text-rose-300 ring-1 ring-rose-500/30">
            <ClockIcon className="h-8 w-8" />
          </div>
          <p className="text-xs font-semibold uppercase tracking-[0.25em] text-rose-400">
            Time is up
          </p>
          <h1 className="mt-2 text-3xl font-bold tracking-tight text-white">
            The room locked you in
          </h1>
          <p className="mx-auto mt-3 max-w-md text-sm text-zinc-400">
            Your session for {session.gameTitle} expired before you could escape. Ready for
            another attempt?
          </p>
          <div className="mt-8 flex justify-center gap-3">
            <Link to="/" className="btn-secondary">
              Back to catalog
            </Link>
            <Link to={`/games/${session.gameId}`} className="btn-primary">
              Try again
            </Link>
          </div>
        </section>
      </div>
    );
  }

  // ---------- Active ----------
  const puzzle = session.currentPuzzle;
  const progressPercent =
    session.totalPuzzles > 0
      ? Math.min(100, Math.round(((puzzle?.order ?? 1) - 1) / session.totalPuzzles * 100))
      : 0;

  return (
    <div className="mx-auto max-w-6xl px-4 py-6 sm:px-6 lg:px-8">
      {/* Top bar */}
      <div className="mb-6 flex flex-wrap items-center justify-between gap-4">
        <div className="min-w-0">
          <p className="text-xs font-semibold uppercase tracking-[0.2em] text-emerald-400">
            {session.gameTitle}
          </p>
          <h1 className="mt-0.5 truncate text-2xl font-bold tracking-tight text-white">
            {puzzle?.title ?? 'Puzzle'}
          </h1>
        </div>

        <div className="flex items-center gap-3">
          <div className="hidden rounded-xl border border-white/10 bg-white/5 px-4 py-2 text-sm text-zinc-300 sm:block">
            <span className="text-zinc-500">Puzzle</span>{' '}
            <span className="font-semibold text-white">{puzzle?.order ?? '—'}</span>
            <span className="text-zinc-500"> / {session.totalPuzzles}</span>
          </div>
          <div
            className={`inline-flex items-center gap-2 rounded-xl border px-4 py-2 text-lg font-bold tabular-nums ${
              urgent
                ? 'border-rose-500/40 bg-rose-500/15 text-rose-300'
                : 'border-white/10 bg-white/5 text-white'
            }`}
            aria-live="polite"
          >
            <ClockIcon className={`h-4 w-4 ${urgent ? 'text-rose-300' : 'text-emerald-400'}`} />
            {remainingSeconds !== null ? formatSeconds(remainingSeconds) : 'No limit'}
          </div>
        </div>
      </div>

      {/* Progress */}
      <div className="mb-6 h-1.5 w-full overflow-hidden rounded-full bg-white/5">
        <div
          className="h-full rounded-full bg-gradient-to-r from-emerald-400 to-teal-400 transition-all duration-500"
          style={{ width: `${progressPercent}%` }}
        />
      </div>

      <div className="grid gap-6 lg:grid-cols-5">
        {/* Story / clues */}
        <aside className="lg:col-span-2">
          <div className="surface sticky top-24 overflow-hidden">
            <button
              type="button"
              onClick={() => setStoryOpen((open) => !open)}
              className="flex w-full items-center justify-between gap-2 px-5 py-4 text-left"
              aria-expanded={storyOpen}
            >
              <span className="flex items-center gap-2">
                <BookOpenIcon className="h-5 w-5 text-amber-300" />
                <span className="text-sm font-bold uppercase tracking-[0.15em] text-amber-300">
                  Story &amp; Clues
                </span>
              </span>
              <span className="text-xs text-zinc-500">{storyOpen ? 'Hide' : 'Show'}</span>
            </button>

            {storyOpen && (
              <div className="border-t border-white/5 px-5 pb-5 pt-4">
                {session.gameStory ? (
                  <>
                    <p className="whitespace-pre-line text-sm leading-7 text-zinc-200">
                      {session.gameStory}
                    </p>
                    <p className="mt-4 flex items-start gap-2 rounded-xl border border-amber-400/15 bg-amber-400/5 px-3 py-2.5 text-xs leading-relaxed text-amber-200/80">
                      <SparklesIcon className="mt-0.5 h-3.5 w-3.5 shrink-0" />
                      The answers to the puzzles are hidden in this story. Look for numbers,
                      names, and sequences.
                    </p>
                  </>
                ) : (
                  <p className="text-sm text-zinc-500">
                    This room has no story attached. Use the puzzle question and hints to
                    find the answer.
                  </p>
                )}
              </div>
            )}
          </div>
        </aside>

        {/* Puzzle + hints */}
        <div className="space-y-6 lg:col-span-3">
          <section className="card">
            <div className="mb-4 flex items-center justify-between gap-2">
              <span className="badge-emerald">
                <PuzzleIcon className="h-3.5 w-3.5" />
                {puzzle?.points ?? 0} points
              </span>
              {puzzle && (
                <span className="text-xs text-zinc-500">Puzzle {puzzle.order}</span>
              )}
            </div>

            {puzzle ? (
              <>
                <p className="text-lg leading-relaxed text-zinc-100">{puzzle.question}</p>

                <form onSubmit={handleSubmitAnswer} className="mt-6 flex flex-col gap-3 sm:flex-row">
                  <input
                    type="text"
                    value={answer}
                    onChange={(e) => setAnswer(e.target.value)}
                    placeholder="Type your answer…"
                    disabled={submitting}
                    autoFocus
                    className="input flex-1"
                    aria-label="Your answer"
                  />
                  <button type="submit" className="btn-primary sm:w-40" disabled={submitting}>
                    {submitting ? 'Checking…' : 'Submit answer'}
                  </button>
                </form>
              </>
            ) : (
              <p className="text-sm text-zinc-500">No active puzzle was found for this session.</p>
            )}

            {feedback && (
              <div
                className={
                  feedback.type === 'error' ? 'alert-error mt-4' : 'alert-success mt-4'
                }
                role="status"
              >
                {feedback.type === 'error' ? (
                  <XCircleIcon className="mt-0.5 h-4 w-4 shrink-0" />
                ) : (
                  <CheckCircleIcon className="mt-0.5 h-4 w-4 shrink-0" />
                )}
                <span>{feedback.text}</span>
              </div>
            )}
            {error && <div className="mt-4"><ErrorAlert message={error} /></div>}
          </section>

          <section className="card">
            <div className="mb-1 flex items-center gap-2">
              <EyeIcon className="h-4 w-4 text-zinc-400" />
              <h2 className="text-sm font-semibold text-zinc-200">Hints</h2>
            </div>
            <p className="mb-4 text-xs text-zinc-500">
              Each hint deducts points from this puzzle. Revealing the same hint again is free.
            </p>

            {puzzle && puzzle.hints.length > 0 ? (
              <ul className="space-y-3">
                {puzzle.hints.map((hint) => {
                  const revealedText = revealedHints[hint.id];
                  return (
                    <li
                      key={hint.id}
                      className="rounded-xl border border-white/10 bg-zinc-900/40 p-4"
                    >
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <div className="flex items-center gap-2">
                          <span className="text-sm font-medium text-zinc-300">
                            Hint {hint.order}
                          </span>
                          <span className="badge-amber">-{hint.penaltyPoints} pts</span>
                        </div>
                        <button
                          type="button"
                          className="btn-secondary btn-sm"
                          onClick={() => handleRevealHint(hint.id)}
                          disabled={revealingHintId === hint.id}
                        >
                          <EyeIcon className="h-3.5 w-3.5" />
                          {revealingHintId === hint.id
                            ? 'Revealing…'
                            : hint.isUsed
                              ? 'Show hint'
                              : 'Reveal hint'}
                        </button>
                      </div>
                      {revealedText && (
                        <p className="mt-3 rounded-lg bg-amber-400/5 px-3 py-2.5 text-sm text-amber-100">
                          {revealedText}
                        </p>
                      )}
                    </li>
                  );
                })}
              </ul>
            ) : (
              <p className="text-sm text-zinc-500">No hints are available for this puzzle.</p>
            )}
          </section>
        </div>
      </div>
    </div>
  );
}
