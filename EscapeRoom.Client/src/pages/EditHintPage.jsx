import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { api } from '../api/client';

export default function EditHintPage() {
  const { gameId, puzzleId, hintId } = useParams();
  const [hint, setHint] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    api.getHints(puzzleId)
      .then((data) => {
        const h = data.find((x) => x.id === hintId);
        if (h) setHint(h);
        setLoading(false);
      })
      .catch((err) => { setError(err.message); setLoading(false); });
  }, [puzzleId, hintId]);

  async function handleSubmit(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      await api.updateHint(hintId, {
        puzzleId,
        text: hint.text,
        penaltyPoints: hint.penaltyPoints,
        order: hint.order
      });
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading hint...</div></div>;
  }

  if (!hint) {
    return (
      <div className="page">
        <div className="alert alert-error">{error || 'Hint not found.'}</div>
        <Link to={`/games/${gameId}/puzzles/${puzzleId}/edit`} className="btn btn-outline">Back to puzzle</Link>
      </div>
    );
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Edit Hint</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Revealing this hint deducts points from the player's score.
          </p>
          {error && <div className="alert alert-error">{error}</div>}
          <form className="form-stack" onSubmit={handleSubmit}>
            <div className="form-row">
              <div className="form-group" style={{ flex: 1 }}>
                <label>Hint Text</label>
                <textarea
                  value={hint.text}
                  onChange={(e) => setHint({ ...hint, text: e.target.value })}
                  required
                  rows={4}
                  maxLength={1000}
                />
              </div>
              <div className="form-group">
                <label>Penalty Points</label>
                <input
                  type="number"
                  value={hint.penaltyPoints}
                  onChange={(e) => setHint({ ...hint, penaltyPoints: parseInt(e.target.value) || 10 })}
                  min={0}
                />
              </div>
              <div className="form-group">
                <label>Order</label>
                <input
                  type="number"
                  value={hint.order}
                  onChange={(e) => setHint({ ...hint, order: parseInt(e.target.value) || 1 })}
                  min={1}
                />
              </div>
            </div>
            <div style={{ display: 'flex', gap: 10 }}>
              <button type="submit" className="btn btn-primary" disabled={submitting}>
                {submitting ? 'Saving...' : 'Save Hint'}
              </button>
              <Link to={`/games/${gameId}/puzzles/${puzzleId}/edit`} className="btn btn-outline">Cancel</Link>
            </div>
          </form>
        </div>
      </section>
    </div>
  );
}
