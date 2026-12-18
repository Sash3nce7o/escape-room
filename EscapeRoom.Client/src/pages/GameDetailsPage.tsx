import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { GameSummary } from '../types';
import { useAuth } from '../context/AuthContext';
import { difficultyBadgeClass, statusBadgeClass } from '../utils/format';
import {
  ArrowLeftIcon,
  BookOpenIcon,
  ClockIcon,
  PencilIcon,
  PlayIcon,
  PuzzleIcon,
  SparklesIcon,
  UserIcon,
} from '../components/Icons';
import { ErrorAlert, PageLoader } from '../components/ui';

export default function GameDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const { user, hasRole } = useAuth();
  const navigate = useNavigate();
  const [game, setGame] = useState<GameSummary | null>(null);
  const [loading, setLoading] = useState(true);
  const [starting, setStarting] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!id) return;
    let cancelled = false;
    setLoading(true);
    setError('');

    api
      .getGame(id)
      .then((data) => {
        if (!cancelled) setGame(data);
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
  }, [id]);

  async function handleStart() {
    if (!id) return;
    if (!user) {
      navigate('/login', { state: { from: `/games/${id}` } });
      return;
    }

    setStarting(true);
    setError('');

    try {
      const session = await api.startSession({ gameId: id });
      navigate(`/play/${session.id}`);
    } catch (err) {
      setError((err as Error).message);
      setStarting(false);
    }
  }

  if (loading) {
    return <PageLoader label="Loading room…" />;
  }

  if (!game) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-16 sm:px-6">
        <ErrorAlert message={error || 'Game not found.'} />
        <Link to="/" className="btn-secondary mt-6 inline-flex">
          <ArrowLeftIcon className="h-4 w-4" />
          Back to catalog
        </Link>
      </div>
    );
  }

  const isOwner = Boolean(user && game.authorId === user.id);
  const isAdmin = hasRole('Admin');
  const canManage = isOwner || isAdmin;
  const canPlay = game.status === 'Published';

  return (
    <div className="mx-auto max-w-4xl px-4 py-10 sm:px-6 lg:px-8">
      <Link
        to="/"
        className="mb-6 inline-flex items-center gap-1.5 text-sm text-zinc-400 transition-colors hover:text-zinc-200"
      >
        <ArrowLeftIcon className="h-4 w-4" />
        Back to catalog
      </Link>

      {error && <ErrorAlert message={error} />}

      <section className="surface overflow-hidden">
        <div className="border-b border-white/5 px-6 py-7 sm:px-8">
          <div className="flex flex-wrap items-center gap-2">
            <span className="badge-sky">{game.categoryName}</span>
            <span className={difficultyBadgeClass(game.difficulty)}>{game.difficulty}</span>
            <span className={statusBadgeClass(game.status)}>{game.status}</span>
          </div>

          <h1 className="mt-4 text-3xl font-bold tracking-tight text-white">{game.title}</h1>
          <p className="mt-3 max-w-2xl text-base leading-relaxed text-zinc-300">
            {game.description}
          </p>

          <div className="mt-6 flex flex-wrap items-center gap-x-6 gap-y-2 text-sm text-zinc-400">
            <span className="inline-flex items-center gap-2">
              <ClockIcon className="h-4 w-4 text-zinc-500" />
              {game.timeLimitMinutes} minutes
            </span>
            <span className="inline-flex items-center gap-2">
              <PuzzleIcon className="h-4 w-4 text-zinc-500" />
              {game.puzzleCount} puzzle{game.puzzleCount === 1 ? '' : 's'}
            </span>
            <span className="inline-flex items-center gap-2">
              <UserIcon className="h-4 w-4 text-zinc-500" />
              {game.authorName}
            </span>
          </div>
        </div>

        {/* Story */}
        {game.story && (
          <div className="px-6 py-7 sm:px-8">
            <div className="rounded-2xl border border-amber-400/20 bg-gradient-to-br from-amber-400/[0.06] to-transparent p-6">
              <div className="mb-3 flex items-center gap-2">
                <BookOpenIcon className="h-5 w-5 text-amber-300" />
                <h2 className="text-sm font-bold uppercase tracking-[0.15em] text-amber-300">
                  The Story
                </h2>
              </div>
              <p className="whitespace-pre-line text-[15px] leading-7 text-zinc-200">
                {game.story}
              </p>
              <p className="mt-4 flex items-start gap-2 text-xs text-amber-200/70">
                <SparklesIcon className="mt-0.5 h-3.5 w-3.5 shrink-0" />
                The clues you need to solve the puzzles are hidden in this story. Read it
                carefully — you can reopen it at any time while playing.
              </p>
            </div>
          </div>
        )}

        {/* Actions */}
        <div className="flex flex-wrap items-center gap-3 border-t border-white/5 bg-zinc-900/40 px-6 py-5 sm:px-8">
          {canPlay ? (
            <button
              type="button"
              className="btn-primary"
              onClick={handleStart}
              disabled={starting}
            >
              <PlayIcon className="h-4 w-4" />
              {starting ? 'Starting…' : 'Play now'}
            </button>
          ) : (
            <span className="text-sm text-zinc-500">
              This room is not published yet.
            </span>
          )}

          {canManage && (
            <>
              <Link to={`/games/${game.id}/puzzles`} className="btn-secondary">
                <PuzzleIcon className="h-4 w-4" />
                Manage puzzles
              </Link>
              <Link to={`/games/${game.id}/edit`} className="btn-secondary">
                <PencilIcon className="h-4 w-4" />
                Edit game
              </Link>
            </>
          )}
        </div>
      </section>
    </div>
  );
}
