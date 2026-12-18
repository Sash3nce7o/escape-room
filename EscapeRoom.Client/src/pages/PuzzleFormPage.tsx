import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { AnswerCheckType, GameSummary, Puzzle, PuzzlePayload } from '../types';
import { ArrowLeftIcon, BookOpenIcon, SparklesIcon } from '../components/Icons';
import { ErrorAlert, PageHeader, PageLoader } from '../components/ui';

const CHECK_TYPES: AnswerCheckType[] = ['ExactMatch', 'CaseInsensitive', 'Numeric', 'NormalizedText'];

export default function PuzzleFormPage() {
  const { gameId, puzzleId } = useParams<{ gameId: string; puzzleId: string }>();
  const navigate = useNavigate();
  const isEdit = Boolean(puzzleId);

  const [game, setGame] = useState<GameSummary | null>(null);
  const [puzzles, setPuzzles] = useState<Puzzle[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const [form, setForm] = useState<Omit<PuzzlePayload, 'gameId'>>({
    title: '',
    question: '',
    answer: '',
    checkType: 'CaseInsensitive',
    points: 100,
    order: 1,
  });

  useEffect(() => {
    if (!gameId) return;
    let cancelled = false;

    Promise.all([api.getGame(gameId), api.getPuzzles(gameId)])
      .then(([g, p]) => {
        if (cancelled) return;
        setGame(g);
        setPuzzles(p);

        const puzzle = isEdit ? p.find((item) => item.id === puzzleId) : undefined;
        if (puzzle) {
          setForm({
            title: puzzle.title,
            question: puzzle.question,
            answer: '',
            checkType: puzzle.checkType,
            points: puzzle.points,
            order: puzzle.order,
          });
        } else {
          setForm((current) => ({ ...current, order: Math.max(0, ...p.map((item) => item.order)) + 1 }));
        }
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, [gameId, puzzleId, isEdit]);

  function setField<K extends keyof Omit<PuzzlePayload, 'gameId'>>(
    key: K,
    value: Omit<PuzzlePayload, 'gameId'>[K],
  ) {
    setForm((current) => ({ ...current, [key]: value }));
  }

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    if (!gameId) return;

    setError('');
    setSubmitting(true);

    try {
      if (isEdit && puzzleId) {
        const payload: PuzzlePayload = { ...form, gameId };
        // An empty answer means "keep the existing one" when editing.
        if (!payload.answer?.trim()) delete payload.answer;
        await api.updatePuzzle(puzzleId, payload);
      } else {
        await api.createPuzzle({ ...form, gameId });
      }
      navigate(`/games/${gameId}/puzzles`);
    } catch (err) {
      setError((err as Error).message || 'Could not save the puzzle.');
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <PageLoader label="Loading puzzle editor…" />;
  }

  return (
    <div className="mx-auto max-w-3xl px-4 py-10 sm:px-6 lg:px-8">
      <Link to={`/games/${gameId}/puzzles`} className="mb-6 inline-flex items-center gap-1.5 text-sm text-zinc-400 hover:text-zinc-200">
        <ArrowLeftIcon className="h-4 w-4" />
        Back to puzzles
      </Link>

      <PageHeader
        eyebrow={game ? `Author studio · ${game.title}` : 'Author studio'}
        title={isEdit ? 'Edit puzzle' : 'New puzzle'}
        subtitle="The answer must be findable in the story. Hints can point players back to the exact sentence."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {game?.story && (
        <details className="surface mb-6 p-5">
          <summary className="flex cursor-pointer items-center gap-2 text-sm font-semibold text-amber-300">
            <BookOpenIcon className="h-4 w-4" />
            Reference: the game story
          </summary>
          <p className="mt-4 whitespace-pre-line text-sm leading-7 text-zinc-300">{game.story}</p>
        </details>
      )}

      <form onSubmit={handleSubmit} className="card space-y-4">
        <div className="grid gap-4 sm:grid-cols-[1fr_auto]">
          <div>
            <label htmlFor="title" className="label">Puzzle title</label>
            <input
              id="title"
              className="input"
              value={form.title}
              onChange={(e) => setField('title', e.target.value)}
              placeholder="The safe code"
              required
              maxLength={200}
            />
          </div>
          <div className="w-full sm:w-28">
            <label htmlFor="order" className="label">Order</label>
            <input
              id="order"
              type="number"
              min={1}
              className="input"
              value={form.order}
              onChange={(e) => setField('order', Number(e.target.value))}
              required
            />
          </div>
        </div>

        <div>
          <label htmlFor="question" className="label">Question shown to the player</label>
          <textarea
            id="question"
            className="input min-h-28 resize-y"
            value={form.question}
            onChange={(e) => setField('question', e.target.value)}
            placeholder="What is the code that opens the safe?"
            required
            maxLength={1000}
          />
        </div>

        <div>
          <label htmlFor="answer" className="label">
            Answer {isEdit && <span className="font-normal normal-case tracking-normal text-zinc-500">(leave blank to keep current)</span>}
          </label>
          <input
            id="answer"
            className="input"
            value={form.answer ?? ''}
            onChange={(e) => setField('answer', e.target.value)}
            placeholder="27"
            required={!isEdit}
          />
          <p className="mt-1 text-xs text-zinc-500">
            The answer is stored as a hash — it is never sent back to the browser.
          </p>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <div>
            <label htmlFor="checkType" className="label">Answer check</label>
            <select
              id="checkType"
              className="input"
              value={form.checkType}
              onChange={(e) => setField('checkType', e.target.value as AnswerCheckType)}
            >
              {CHECK_TYPES.map((type) => (
                <option key={type} value={type}>{type}</option>
              ))}
            </select>
          </div>
          <div>
            <label htmlFor="points" className="label">Points</label>
            <input
              id="points"
              type="number"
              min={1}
              className="input"
              value={form.points}
              onChange={(e) => setField('points', Number(e.target.value))}
              required
            />
          </div>
        </div>

        <div className="flex items-start gap-2 rounded-xl border border-emerald-400/15 bg-emerald-400/5 px-4 py-3 text-xs leading-relaxed text-emerald-200/80">
          <SparklesIcon className="mt-0.5 h-4 w-4 shrink-0" />
          <span>
            Use {puzzles.length > 0 ? 'a unique order number' : 'order 1 for the first puzzle'}.
            Players solve puzzles in order, and hints deduct points from the puzzle they belong to.
          </span>
        </div>

        <div className="flex flex-wrap gap-3 pt-2">
          <button type="submit" className="btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save puzzle' : 'Create puzzle'}
          </button>
          <Link to={`/games/${gameId}/puzzles`} className="btn-secondary">Cancel</Link>
        </div>
      </form>
    </div>
  );
}
