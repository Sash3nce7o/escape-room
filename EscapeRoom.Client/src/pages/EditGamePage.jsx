import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { api } from '../api/client';

export default function EditGamePage() {
  const { user } = useAuth();
  const [games, setGames] = useState([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.getMyGames()
      .then((data) => { setGames(data); setLoading(false); })
      .catch((err) => { setError(err.message); setLoading(false); });
  }, []);

  if (loading) {
    return <div className="page"><div className="page-loading">Loading your games...</div></div>;
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>My Games</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Manage your games. Published games appear in the catalog for players.
          </p>
          {error && <div className="alert alert-error">{error}</div>}

          {games.length === 0 && (
            <div className="empty-state">
              <h2>No games yet</h2>
              <p>Create your first escape room to get started.</p>
            </div>
          )}

          <div className="game-grid">
            {games.map((game) => (
              <article key={game.id} className="game-card">
                <div className="game-card-top">
                  <span className="badge badge-category">{game.categoryName}</span>
                  <span className={`badge badge-${game.difficulty.toLowerCase()}`}>{game.difficulty}</span>
                  <span className={`badge badge-${game.status.toLowerCase()}`}>{game.status}</span>
                </div>
                <Link to={`/games/${game.id}/edit`}>
                  <h2>{game.title}</h2>
                </Link>
                <p className="game-description">{game.description}</p>
                <div className="game-meta">
                  <span>{game.timeLimitMinutes} min</span>
                  <span>{game.puzzleCount} puzzles</span>
                </div>
                <div className="game-card-footer">
                  <span className="author">{game.authorName}</span>
                  <div style={{ display: 'flex', gap: 8 }}>
                    <Link to={`/games/${game.id}/puzzles`} className="btn btn-outline" style={{ padding: '6px 12px', fontSize: '0.85rem' }}>
                      Puzzles
                    </Link>
                    <Link to={`/games/${game.id}/edit`} className="btn btn-outline" style={{ padding: '6px 12px', fontSize: '0.85rem' }}>
                      Edit
                    </Link>
                  </div>
                </div>
              </article>
            ))}
          </div>
        </div>
      </section>
    </div>
  );
}
