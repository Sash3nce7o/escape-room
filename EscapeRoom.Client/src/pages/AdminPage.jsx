import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';

export default function AdminPage() {
  const [stats, setStats] = useState(null);
  const [games, setGames] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;
    api.getAdminStats()
      .then((data) => { if (!cancelled) setStats(data); })
      .catch((err) => { if (!cancelled) setError(err.message); });

    api.getAdminGames()
      .then((data) => { if (!cancelled) setGames(data); })
      .catch((err) => { if (!cancelled) setError(err.message); });

    api.getAdminUsers()
      .then((data) => { if (!cancelled) setUsers(data); })
      .catch((err) => { if (!cancelled) setError(err.message); })
      .finally(() => { if (!cancelled) setLoading(false); });

    return () => { cancelled = true; };
  }, []);

  async function moderateGame(gameId, status) {
    try {
      await api.moderateGame(gameId, status);
      setGames(games.map((g) => g.id === gameId ? { ...g, status } : g));
    } catch (err) {
      setError(err.message);
    }
  }

  async function updateUserRole(userId, role) {
    try {
      await api.updateUserRole(userId, role);
      setUsers(users.map((u) => u.id === userId ? { ...u, roles: [role] } : u));
    } catch (err) {
      setError(err.message);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading admin panel...</div></div>;
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Admin Panel</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Moderate games, manage users, and view platform statistics.
          </p>
          {error && <div className="alert alert-error">{error}</div>}

          <div className="admin-grid">
            <div className="admin-stat">
              <div className="value">{stats?.totalGames ?? 0}</div>
              <div className="label">Total Games</div>
            </div>
            <div className="admin-stat">
              <div className="value">{stats?.publishedGames ?? 0}</div>
              <div className="label">Published Games</div>
            </div>
            <div className="admin-stat">
              <div className="value">{stats?.totalUsers ?? 0}</div>
              <div className="label">Total Users</div>
            </div>
            <div className="admin-stat">
              <div className="value">{stats?.completedSessions ?? 0}</div>
              <div className="label">Completed Sessions</div>
            </div>
            <div className="admin-stat">
              <div className="value">{stats?.openReports ?? 0}</div>
              <div className="label">Open Reports</div>
            </div>
          </div>

          <div style={{ marginTop: 32 }}>
            <h2>All Games</h2>
            <div className="table-wrapper">
              <table className="table">
                <thead>
                  <tr>
                    <th>Title</th>
                    <th>Author</th>
                    <th>Status</th>
                    <th>Puzzles</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {games.map((g) => (
                    <tr key={g.id}>
                      <td>{g.title}</td>
                      <td>{g.authorEmail || g.authorId}</td>
                      <td>
                        <span className={`badge badge-${g.status.toLowerCase()}`}>{g.status}</span>
                      </td>
                      <td>{g.puzzleCount}</td>
                      <td>
                        <select
                          value={g.status}
                          onChange={(e) => moderateGame(g.id, e.target.value)}
                          style={{
                            background: 'var(--bg-dark)',
                            border: '1px solid var(--border)',
                            color: 'var(--text)',
                            padding: '4px 8px',
                            borderRadius: '6px',
                            fontSize: '0.85rem'
                          }}
                        >
                          <option value="Draft">Draft</option>
                          <option value="Published">Published</option>
                          <option value="Unpublished">Unpublished</option>
                          <option value="Rejected">Rejected</option>
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div style={{ marginTop: 32 }}>
            <h2>Users</h2>
            <div className="table-wrapper">
              <table className="table">
                <thead>
                  <tr>
                    <th>Email</th>
                    <th>Username</th>
                    <th>Roles</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {users.map((u) => (
                    <tr key={u.id}>
                      <td>{u.email}</td>
                      <td>{u.userName}</td>
                      <td>{u.roles.join(', ')}</td>
                      <td>
                        <select
                          value={u.roles[0] || 'Player'}
                          onChange={(e) => updateUserRole(u.id, e.target.value)}
                          style={{
                            background: 'var(--bg-dark)',
                            border: '1px solid var(--border)',
                            color: 'var(--text)',
                            padding: '4px 8px',
                            borderRadius: '6px',
                            fontSize: '0.85rem'
                          }}
                        >
                          <option value="Player">Player</option>
                          <option value="Author">Author</option>
                          <option value="Admin">Admin</option>
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
