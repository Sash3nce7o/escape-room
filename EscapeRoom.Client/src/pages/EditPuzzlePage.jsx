import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { api } from '../api/client';

export default function EditPuzzlePage() {
  const { gameId, puzzleId } = useParams();
  const [puzzle, setPuzzle] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api.getPuzzles(gameId)
      .then((data) => {
        const p = data.find((x) => x.id === puzzleId);
        if (p) setPuzzle(p);
        setLoading(false);
      })
      .catch((err) => { setError(err.message); setLoading(false); });
  }, [gameId, puzzleId]);

  async function handleSubmit(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      await api.updatePuzzle(puzzleId, {
        gameId,
        title: puzzle.title,
        question: puzzle.question,
        answer: puzzle.answer,
        checkType: puzzle.checkType,
        points: puzzle.points,
        order: puzzle.order
      });
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading puzzle...</div></div>;
  }

  if (!puzzle) {
    return (
      <div className="page">
        <div className="alert alert-error">{error || 'Puzzle not found.'}</div>
        <Link to={`/games/${gameId}/puzzles`} className="btn btn-outline">Back to puzzles</Link>
      </div>
    );
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Edit Puzzle</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            The answer is stored securely on the server and is never sent to the client.
          </p>
          {error && <div className="alert alert-error">{error}</div>}
          <form className="form-stack" onSubmit={handleSubmit}>
            <div className="form-row">
              <div className="form-group" style={{ flex: 1 }}>
                <label>Title</label>
                <input
                  type="text"
                  value={puzzle.title}
                  onChange={(e) => setPuzzle({ ...puzzle, title: e.target.value })}
                  required
                />
              </div>
              <div className="form-group">
                <label>Points</label>
                <input
                  type="number"
                  value={puzzle.points}
                  onChange={(e) => setPuzzle({ ...puzzle, points: parseInt(e.target.value) || 100 })}
                  min={1}
                />
              </div>
              <div className="form-group">
                <label>Order</label>
                <input
                  type="number"
                  value={puzzle.order}
                  onChange={(e) => setPuzzle({ ...puzzle, order: parseInt(e.target.value) || 1 })}
                  min={1}
                />
              </div>
            </div>
            <div className="form-group">
              <label>Question</label>
              <textarea
                value={puzzle.question}
                onChange={(e) => setPuzzle({ ...puzzle, question: e.target.value })}
                required
                rows={3}
              />
            </div>
            <div className="form-row">
              <div className="form-group">
                <label>Answer</label>
                <input
                  type="text"
                  value={puzzle.answer || ''}
                  onChange={(e) => setPuzzle({ ...puzzle, answer: e.target.value })}
                  required
                />
              </div>
              <div className="form-group">
                <label>Check Type</label>
                <select value={puzzle.checkType} onChange={(e) => setPuzzle({ ...puzzle, checkType: e.target.value })}>
                  <option value="ExactMatch">Exact Match</option>
                  <option value="CaseInsensitive">Case Insensitive</option>
                  <option value="Numeric">Numeric</option>
                  <option value="NormalizedText">Normalized Text</option>
                </select>
              </div>
            </div>
            <div style={{ display: 'flex', gap: 10 }}>
              <button type="submit" className="btn btn-primary" disabled={submitting}>
                {submitting ? 'Saving...' : 'Save Puzzle'}
              </button>
              <Link to={`/games/${gameId}/puzzles`} className="btn btn-outline">Cancel</Link>
            </div>
          </form>
        </div>
      </section>
    </div>
  );
}
