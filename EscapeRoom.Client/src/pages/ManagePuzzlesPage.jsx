import { useState, useEffect } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client';

export default function ManagePuzzlesPage() {
  const { gameId } = useParams();
  const [puzzles, setPuzzles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [deletingId, setDeletingId] = useState(null);

  useEffect(() => {
    api.getPuzzles(gameId)
      .then((data) => { setPuzzles(data); setLoading(false); })
      .catch((err) => { setError(err.message); setLoading(false); });
  }, [gameId]);

  async function handleDelete(puzzleId) {
    if (!confirm('Delete this puzzle? All its hints will be removed too.')) return;
    setDeletingId(puzzleId);
    try {
      await api.deletePuzzle(puzzleId);
      setPuzzles(puzzles.filter((p) => p.id !== puzzleId));
    } catch (err) {
      setError(err.message);
    } finally {
      setDeletingId(null);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading puzzles...</div></div>;
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 16 }}>
          <div>
            <h1>Manage Puzzles</h1>
            <p style={{ color: '#c5c5ce', marginTop: 6 }}>
              Puzzles unlock in order. Correct answers advance to the next puzzle.
            </p>
          </div>
          <Link to={`/games/${gameId}/puzzles/new`} className="btn btn-primary">
            Add Puzzle
          </Link>
        </div>
        {error && <div className="alert alert-error">{error}</div>}

        {puzzles.length === 0 && (
          <div className="empty-state">
            <h2>No puzzles yet</h2>
            <p>Add your first puzzle to start building the game.</p>
          </div>
        )}

        <div className="table-wrapper">
          <table className="table">
            <thead>
              <tr>
                <th>Order</th>
                <th>Title</th>
                <th>Question</th>
                <th>Type</th>
                <th>Points</th>
                <th>Hints</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {puzzles.map((p) => (
                <tr key={p.id}>
                  <td>{p.order}</td>
                  <td>{p.title}</td>
                  <td>{p.question}</td>
                  <td>{p.checkType}</td>
                  <td>{p.points}</td>
                  <td>{p.hints?.length || 0}</td>
                  <td>
                    <div style={{ display: 'flex', gap: 6 }}>
                      <Link to={`/games/${gameId}/puzzles/${p.id}/edit`} className="btn btn-outline" style={{ padding: '6px 12px', fontSize: '0.85rem' }}>
                        Edit
                      </Link>
                      <button
                        type="button"
                        className="btn btn-danger"
                        onClick={() => handleDelete(p.id)}
                        disabled={deletingId === p.id}
                        style={{ padding: '6px 12px', fontSize: '0.85rem' }}
                      >
                        {deletingId === p.id ? 'Deleting...' : 'Delete'}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}
