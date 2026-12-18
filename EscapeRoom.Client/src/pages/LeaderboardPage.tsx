import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { GameSummary, LeaderboardEntry } from '../types';
import { TrophyIcon, UserIcon } from '../components/Icons';
import { EmptyState, ErrorAlert, PageHeader, PageLoader } from '../components/ui';

export default function LeaderboardPage() {
  const { gameId } = useParams<{ gameId: string }>();
  const [entries, setEntries] = useState<LeaderboardEntry[]>([]);
  const [games, setGames] = useState<GameSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    api.getGames().then(setGames).catch(() => {});
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError('');

    const request = gameId ? api.getGameLeaderboard(gameId) : api.getGlobalLeaderboard();

    request
      .then((data) => {
        if (!cancelled) setEntries(data);
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, [gameId]);

  const currentGame = games.find((game) => game.id === gameId);

  return (
    <div className="mx-auto max-w-4xl px-4 py-10 sm:px-6 lg:px-8">
      <PageHeader
        eyebrow="Hall of fame"
        title={gameId ? `${currentGame?.title ?? 'Game'} leaderboard` : 'Global leaderboard'}
        subtitle="Ranked by total score across completed escape rooms. Hints cost points, so use them wisely."
        actions={
          <div className="flex flex-wrap gap-2">
            <Link to="/leaderboard" className={!gameId ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'}>
              Global
            </Link>
            {games.slice(0, 5).map((game) => (
              <Link
                key={game.id}
                to={`/leaderboard/game/${game.id}`}
                className={gameId === game.id ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'}
              >
                {game.title}
              </Link>
            ))}
          </div>
        }
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {loading ? (
        <PageLoader label="Loading leaderboard…" />
      ) : entries.length === 0 ? (
        <EmptyState
          icon={<TrophyIcon className="h-5 w-5" />}
          title="No scores yet"
          description="No one has completed a room on this leaderboard yet. Be the first to escape."
          action={<Link to="/" className="btn-primary">Browse rooms</Link>}
        />
      ) : (
        <div className="surface overflow-hidden">
          <table className="table">
            <thead>
              <tr>
                <th className="w-16">Rank</th>
                <th>Player</th>
                <th className="text-right">Games</th>
                <th className="text-right">Total score</th>
              </tr>
            </thead>
            <tbody>
              {entries.map((entry, index) => (
                <tr key={entry.userId}>
                  <td>
                    {index < 3 ? (
                      <span className={`flex h-8 w-8 items-center justify-center rounded-lg text-sm font-bold ${
                        index === 0
                          ? 'bg-amber-400/15 text-amber-300'
                          : index === 1
                            ? 'bg-zinc-400/15 text-zinc-300'
                            : 'bg-orange-400/15 text-orange-300'
                      }`}>
                        {index + 1}
                      </span>
                    ) : (
                      <span className="pl-2 text-sm text-zinc-500">{index + 1}</span>
                    )}
                  </td>
                  <td>
                    <div className="flex items-center gap-2.5">
                      <span className="flex h-8 w-8 items-center justify-center rounded-lg bg-white/5 text-zinc-400">
                        <UserIcon className="h-4 w-4" />
                      </span>
                      <div className="min-w-0">
                        <div className="truncate font-medium text-zinc-100">{entry.userName}</div>
                        <div className="truncate text-xs text-zinc-500">{entry.email}</div>
                      </div>
                    </div>
                  </td>
                  <td className="text-right tabular-nums">{entry.gamesCompleted}</td>
                  <td className="text-right font-bold tabular-nums text-emerald-300">{entry.totalScore}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
