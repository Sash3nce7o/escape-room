import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';

export default function LeaderboardPage() {
  const [global, setGlobal] = useState([]);
  const [gameId, setGameId] = useState('');
  const [gameEntries, setGameEntries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;
    api.getGlobalLeaderboard()
      .then((data) => { if (!cancelled) setGlobal(data); })
      .catch((err) => { if (!cancelled) setError(err.message); })
      .finally(() => { if (!cancelled) setLoading(false); });
    return () => { cancelled = true; };
  }, []);

  async function loadGameLeaderboard() {
    if (!gameId) return;
    try {
      const data = await api.getGameLeaderboard(gameId);
      setGameEntries(data);
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Leaderboard</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Top players by total score across completed escape rooms.
          </p>
          {error && <div className="alert alert-error">{error}</div>}

          <div style={{ display: 'flex', gap: 16, marginBottom: 24, flexWrap: 'wrap' }}>
            <div className="form-group" style={{ minWidth: 200 }}>
              <label>View game leaderboard</label>
              <select value={gameId} onChange={(e) => setGameId(e.target.value)} onBlur={loadGameLeaderboard}>
                <option value="">Select a game...</option>
              </select>
            </div>
            <button type="button" className="btn btn-outline" onClick={() => { setGameId(''); setGameEntries([]); }}>
              Global
            </button>
          </div>

          <div className="table-wrapper">
            <table className="table">
              <thead>
                <tr>
                  <th>#</th>
                  <th>Player</th>
                  <th>Total Score</th>
                  <th>Games Completed</th>
                </tr>
              </thead>
              <tbody>
                {(gameId ? gameEntries : global).map((entry, index) => (
                  <tr key={entry.userId}>
                    <td>{index + 1}</td>
                    <td>{entry.userName}</td>
                    <td>{entry.totalScore}</td>
                    <td>{entry.gamesCompleted}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </section>
    </div>
  );
}
