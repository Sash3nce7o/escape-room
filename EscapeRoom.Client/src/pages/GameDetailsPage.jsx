import { useState, useEffect } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../context/AuthContext';

export default function GameDetailsPage() {
  const { id } = useParams();
  const { user } = useAuth();
  const navigate = useNavigate();
  const [game, setGame] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    api.getGame(id)
      .then((data) => { if (!cancelled) setGame(data); })
      .catch((err) => { if (!cancelled) setError(err.message); })
      .finally(() => { if (!cancelled) setLoading(false); });

    return () => { cancelled = true; };
  }, [id]);

  async function handleStart() {
    if (!user) {
      navigate('/login');
      return;
    }
    try {
      const session = await api.startSession({ gameId: id });
      navigate(`/play/${session.id}`);
    } catch (err) {
      setError(err.message);
    }
  }

  if (loading) {
    return (
      <div className="page">
        <div className="page-loading">Loading game...</div>
      </div>
    );
  }

  if (!game) {
    return (
      <div className="page error-page">
        <div className="alert alert-error">{error || 'Game not found.'}</div>
        <Link to="/" className="btn btn-outline">Back to catalog</Link>
      </div>
    );
  }

  const canPlay = game.status === 'Published' || (user && game.authorId === user.id);

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <div className="game-card-top" style={{ marginBottom: 20 }}>
            <span className="badge badge-category">{game.categoryName}</span>
            <span className={`badge badge-${game.difficulty.toLowerCase()}`}>{game.difficulty}</span>
            <span className={`badge badge-${game.status.toLowerCase()}`}>{game.status}</span>
          </div>
          <h1>{game.title}</h1>
          <p style={{ fontSize: '1.05rem', color: '#c5c5ce', lineHeight: 1.6, marginBottom: 24 }}>
            {game.description}
          </p>
          <div className="game-meta" style={{ fontSize: '1rem', marginBottom: 24 }}>
            <span><strong>Time limit:</strong> {game.timeLimitMinutes} minutes</span>
            <span><strong>Puzzles:</strong> {game.puzzleCount}</span>
            <span><strong>Author:</strong> {game.authorName}</span>
          </div>
          <div style={{ display: 'flex', gap: 12, flexWrap: 'wrap' }}>
            <Link to="/" className="btn btn-outline">Back to catalog</Link>
            {canPlay && (
              <button type="button" className="btn btn-primary" onClick={handleStart}>
                Play
              </button>
            )}
            {!canPlay && (
              <span className="badge badge-draft">Not available</span>
            )}
          </div>
        </div>
      </section>
    </div>
  );
}
