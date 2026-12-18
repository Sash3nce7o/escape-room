import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { AdminGame, AdminStats, AdminUser } from '../types';
import { statusBadgeClass } from '../utils/format';
import { AlertTriangleIcon, ShieldIcon, UsersIcon } from '../components/Icons';
import { ErrorAlert, PageHeader, PageLoader } from '../components/ui';

const GAME_STATUSES = ['Published', 'Draft', 'PendingReview', 'Unpublished', 'Rejected'];
const USER_ROLES = ['Player', 'Author', 'Admin'];

export default function AdminPage() {
  const [stats, setStats] = useState<AdminStats | null>(null);
  const [games, setGames] = useState<AdminGame[]>([]);
  const [users, setUsers] = useState<AdminUser[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [actionId, setActionId] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    Promise.all([api.getAdminStats(), api.getAdminGames(), api.getAdminUsers()])
      .then(([s, g, u]) => {
        if (!cancelled) {
          setStats(s);
          setGames(g);
          setUsers(u);
        }
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, []);

  async function handleModerate(game: AdminGame, status: string) {
    setActionId(game.id);
    setError('');
    try {
      await api.moderateGame(game.id, status);
      setGames((current) => current.map((item) => item.id === game.id ? { ...item, status: status as AdminGame['status'] } : item));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setActionId(null);
    }
  }

  async function handleRole(user: AdminUser, role: string) {
    setActionId(user.id);
    setError('');
    try {
      await api.updateUserRole(user.id, role);
      setUsers((current) => current.map((item) => item.id === user.id ? { ...item, roles: [role] } : item));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setActionId(null);
    }
  }

  if (loading) {
    return <PageLoader label="Loading admin console…" />;
  }

  const statCards = [
    { label: 'Games', value: stats?.totalGames ?? 0, tone: 'text-emerald-300' },
    { label: 'Published', value: stats?.publishedGames ?? 0, tone: 'text-sky-300' },
    { label: 'Users', value: stats?.totalUsers ?? 0, tone: 'text-violet-300' },
    { label: 'Sessions', value: stats?.totalSessions ?? 0, tone: 'text-amber-300' },
    { label: 'Escapes', value: stats?.completedSessions ?? 0, tone: 'text-emerald-300' },
    { label: 'Open reports', value: stats?.openReports ?? 0, tone: 'text-rose-300' },
  ];

  return (
    <div className="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8">
      <PageHeader
        eyebrow="Administration"
        title="Admin console"
        subtitle="Review submitted rooms, manage user roles, and keep an eye on platform activity."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      <section className="mb-8 grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
        {statCards.map((card) => (
          <div key={card.label} className="card p-4">
            <div className={`text-2xl font-bold tabular-nums ${card.tone}`}>{card.value}</div>
            <div className="mt-0.5 text-xs text-zinc-500">{card.label}</div>
          </div>
        ))}
      </section>

      <section className="mb-8">
        <div className="mb-4 flex items-center gap-2">
          <ShieldIcon className="h-5 w-5 text-emerald-400" />
          <h2 className="text-lg font-semibold text-white">Game moderation</h2>
        </div>

        {games.length === 0 ? (
          <p className="surface p-6 text-sm text-zinc-500">No games to review.</p>
        ) : (
          <div className="surface overflow-x-auto">
            <table className="table min-w-[52rem]">
              <thead>
                <tr>
                  <th>Game</th>
                  <th>Author</th>
                  <th>Puzzles</th>
                  <th>Status</th>
                  <th>Set status</th>
                </tr>
              </thead>
              <tbody>
                {games.map((game) => (
                  <tr key={game.id}>
                    <td>
                      <div className="font-medium text-zinc-100">{game.title}</div>
                      <div className="max-w-xs truncate text-xs text-zinc-500">{game.description}</div>
                    </td>
                    <td className="text-xs">{game.authorEmail}</td>
                    <td className="tabular-nums">{game.puzzleCount}</td>
                    <td><span className={statusBadgeClass(game.status)}>{game.status}</span></td>
                    <td>
                      <select
                        className="input w-auto py-1.5 text-xs"
                        value={game.status}
                        disabled={actionId === game.id}
                        onChange={(e) => handleModerate(game, e.target.value)}
                      >
                        {GAME_STATUSES.map((status) => (
                          <option key={status} value={status}>{status}</option>
                        ))}
                      </select>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <section>
        <div className="mb-4 flex items-center gap-2">
          <UsersIcon className="h-5 w-5 text-sky-400" />
          <h2 className="text-lg font-semibold text-white">Users &amp; roles</h2>
        </div>

        <div className="surface overflow-x-auto">
          <table className="table min-w-[40rem]">
            <thead>
              <tr>
                <th>User</th>
                <th>Email</th>
                <th>Role</th>
              </tr>
            </thead>
            <tbody>
              {users.map((user) => (
                <tr key={user.id}>
                  <td className="font-medium text-zinc-100">{user.userName}</td>
                  <td className="text-xs">{user.email}</td>
                  <td>
                    <select
                      className="input w-auto py-1.5 text-xs"
                      value={user.roles[0] ?? 'Player'}
                      disabled={actionId === user.id}
                      onChange={(e) => handleRole(user, e.target.value)}
                    >
                      {USER_ROLES.map((role) => (
                        <option key={role} value={role}>{role}</option>
                      ))}
                    </select>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <p className="mt-4 flex items-start gap-2 text-xs text-zinc-500">
          <AlertTriangleIcon className="mt-0.5 h-3.5 w-3.5 shrink-0" />
          Changing your own role may remove access to this console.
        </p>
      </section>
    </div>
  );
}
