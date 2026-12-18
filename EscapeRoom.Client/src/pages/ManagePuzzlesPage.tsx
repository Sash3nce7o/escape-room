import { useEffect, useState } from 'react';
import { Link, useLocation, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { GameSummary, Puzzle } from '../types';
import { checkTypeLabel } from '../utils/format';
import {
  ArrowLeftIcon,
  EyeIcon,
  PencilIcon,
  PlusIcon,
  PuzzleIcon,
  TrashIcon,
} from '../components/Icons';
import { EmptyState, ErrorAlert, PageHeader, PageLoader } from '../components/ui';

export default function ManagePuzzlesPage() {
  const { gameId } = useParams<{ gameId: string }>();
  const location = useLocation();
  const message = (location.state as { message?: string } | null)?.message ?? '';

  const [game, setGame] = useState<GameSummary | null>(null);
  const [puzzles, setPuzzles] = useState<Puzzle[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [deletingId, setDeletingId] = useState<string | null>(null);

  useEffect(() => {
    if (!gameId) return;
    let cancelled = false;

    Promise.all([api.getGame(gameId), api.getPuzzles(gameId)])
      .then(([g, p]) => {
        if (!cancelled) {
          setGame(g);
          setPuzzles([...p].sort((a, b) => a.order - b.order));
        }
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, [gameId]);

  async function handleDelete(puzzle: Puzzle) {
    if (!window.confirm(`Delete puzzle ${puzzle.order}: "${puzzle.title}"? Its hints will also be removed.`)) {
      return;
    }
    setDeletingId(puzzle.id);
    setError('');

    try {
      await api.deletePuzzle(puzzle.id);
      setPuzzles((current) => current.filter((p) => p.id !== puzzle.id));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setDeletingId(null);
    }
  }

  if (loading) {
    return <PageLoader label="Loading puzzles…" />;
  }

  return (
    <div className="mx-auto max-w-5xl px-4 py-10 sm:px-6 lg:px-8">
      <Link
        to={gameId ? `/games/${gameId}` : '/games/mine'}
        className="mb-6 inline-flex items-center gap-1.5 text-sm text-zinc-400 hover:text-zinc-200"
      >
        <ArrowLeftIcon className="h-4 w-4" />
        Back to game
      </Link>

      <PageHeader
        eyebrow={game ? `Author studio · ${game.title}` : 'Author studio'}
        title="Puzzles & Hints"
        subtitle="Each answer should be discoverable from the game's story. Add puzzles in the order players will solve them, then attach hints that point back to the narrative."
        actions={
          <Link to={`/games/${gameId}/puzzles/new`} className="btn-primary">
            <PlusIcon className="h-4 w-4" />
            New puzzle
          </Link>
        }
      />

      {message && <div className="mb-6 alert-success">{message}</div>}
      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {game?.story && (
        <details className="surface mb-6 p-5">
          <summary className="cursor-pointer text-sm font-semibold text-amber-300">
            Preview the story the answers must come from
          </summary>
          <p className="mt-4 whitespace-pre-line text-sm leading-7 text-zinc-300">{game.story}</p>
        </details>
      )}

      {puzzles.length === 0 ? (
        <EmptyState
          icon={<PuzzleIcon className="h-5 w-5" />}
          title="No puzzles yet"
          description="Add the first puzzle. Its answer must be something the story reveals."
          action={
            <Link to={`/games/${gameId}/puzzles/new`} className="btn-primary">
              <PlusIcon className="h-4 w-4" />
              Add the first puzzle
            </Link>
          }
        />
      ) : (
        <div className="space-y-4">
          {puzzles.map((puzzle) => (
            <article key={puzzle.id} className="card">
              <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="badge-emerald">Order {puzzle.order}</span>
                    <span className="badge-sky">{puzzle.points} pts</span>
                    <span className="badge-zinc">{checkTypeLabel(puzzle.checkType)}</span>
                    <span className="badge-amber">{puzzle.hints.length} hint{puzzle.hints.length === 1 ? '' : 's'}</span>
                  </div>
                  <h2 className="mt-3 text-lg font-semibold text-white">{puzzle.title}</h2>
                  <p className="mt-1.5 text-sm leading-relaxed text-zinc-400">{puzzle.question}</p>

                  {puzzle.hints.length > 0 && (
                    <ul className="mt-4 space-y-1.5 border-l-2 border-amber-400/20 pl-3 text-xs text-zinc-400">
                      {puzzle.hints.map((hint) => (
                        <li key={hint.id}>
                          <span className="font-semibold text-amber-200/80">Hint {hint.order}:</span>{' '}
                          {hint.text} <span className="text-zinc-600">(−{hint.penaltyPoints} pts)</span>
                        </li>
                      ))}
                    </ul>
                  )}
                </div>

                <div className="flex flex-wrap items-center gap-2 sm:flex-col sm:items-stretch">
                  <Link to={`/games/${gameId}/puzzles/${puzzle.id}/hints/new`} className="btn-secondary btn-sm">
                    <PlusIcon className="h-3.5 w-3.5" />
                    Add hint
                  </Link>
                  <Link to={`/games/${gameId}/puzzles/${puzzle.id}/edit`} className="btn-secondary btn-sm">
                    <PencilIcon className="h-3.5 w-3.5" />
                    Edit
                  </Link>
                  <button
                    type="button"
                    className="btn-danger btn-sm"
                    onClick={() => handleDelete(puzzle)}
                    disabled={deletingId === puzzle.id}
                  >
                    <TrashIcon className="h-3.5 w-3.5" />
                    {deletingId === puzzle.id ? '…' : 'Delete'}
                  </button>
                  {puzzle.hints.length > 0 && (
                    <span className="inline-flex items-center gap-1 text-xs text-zinc-500 sm:justify-center">
                      <EyeIcon className="h-3.5 w-3.5" />
                      Hints shown during play
                    </span>
                  )}
                </div>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
