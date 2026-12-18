import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import type { GameSummary } from '../types';
import { difficultyBadgeClass, statusBadgeClass } from '../utils/format';
import {
  ClockIcon,
  PencilIcon,
  PlusIcon,
  PuzzleIcon,
  TrashIcon,
} from '../components/Icons';
import { EmptyState, ErrorAlert, PageHeader, PageLoader } from '../components/ui';

export default function MyGamesPage() {
  const [games, setGames] = useState<GameSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [deletingId, setDeletingId] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    api
      .getMyGames()
      .then((data) => {
        if (!cancelled) setGames(data);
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
  }, []);

  async function handleDelete(game: GameSummary) {
    if (!window.confirm(`Delete "${game.title}"? This cannot be undone.`)) return;
    setDeletingId(game.id);
    setError('');

    try {
      await api.deleteGame(game.id);
      setGames((current) => current.filter((g) => g.id !== game.id));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setDeletingId(null);
    }
  }

  if (loading) {
    return <PageLoader label="Loading your games…" />;
  }

  return (
    <div className="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8">
      <PageHeader
        eyebrow="Author studio"
        title="My Games"
        subtitle="Create escape rooms, write the story that hides the clues, and manage puzzles and hints."
        actions={
          <Link to="/games/new" className="btn-primary">
            <PlusIcon className="h-4 w-4" />
            New game
          </Link>
        }
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {games.length === 0 ? (
        <EmptyState
          icon={<PuzzleIcon className="h-5 w-5" />}
          title="No games yet"
          description="Create your first escape room. You can add puzzles and hints right after."
          action={
            <Link to="/games/new" className="btn-primary">
              <PlusIcon className="h-4 w-4" />
              Create your first game
            </Link>
          }
        />
      ) : (
        <div className="space-y-4">
          {games.map((game) => (
            <article key={game.id} className="card">
              <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="badge-sky">{game.categoryName}</span>
                    <span className={difficultyBadgeClass(game.difficulty)}>{game.difficulty}</span>
                    <span className={statusBadgeClass(game.status)}>{game.status}</span>
                  </div>
                  <Link
                    to={`/games/${game.id}`}
                    className="mt-2 inline-block text-lg font-semibold text-white hover:text-emerald-300"
                  >
                    {game.title}
                  </Link>
                  <p className="mt-1 line-clamp-2 text-sm text-zinc-400">{game.description}</p>

                  <div className="mt-3 flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-zinc-500">
                    <span className="inline-flex items-center gap-1.5">
                      <ClockIcon className="h-3.5 w-3.5" />
                      {game.timeLimitMinutes} min
                    </span>
                    <span className="inline-flex items-center gap-1.5">
                      <PuzzleIcon className="h-3.5 w-3.5" />
                      {game.puzzleCount} puzzle{game.puzzleCount === 1 ? '' : 's'}
                    </span>
                    <span>{game.story ? 'Has story & clues' : 'No story yet'}</span>
                  </div>
                </div>

                <div className="flex flex-wrap items-center gap-2 sm:flex-col sm:items-stretch">
                  <Link to={`/games/${game.id}/puzzles`} className="btn-secondary btn-sm">
                    <PuzzleIcon className="h-3.5 w-3.5" />
                    Manage puzzles
                  </Link>
                  <div className="flex gap-2">
                    <Link
                      to={`/games/${game.id}/edit`}
                      className="btn-secondary btn-sm flex-1"
                    >
                      <PencilIcon className="h-3.5 w-3.5" />
                      Edit
                    </Link>
                    <button
                      type="button"
                      className="btn-danger btn-sm"
                      onClick={() => handleDelete(game)}
                      disabled={deletingId === game.id}
                    >
                      <TrashIcon className="h-3.5 w-3.5" />
                      {deletingId === game.id ? '…' : 'Delete'}
                    </button>
                  </div>
                </div>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
