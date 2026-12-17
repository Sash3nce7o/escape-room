import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { api } from '../api/client';

export default function ReportsPage() {
  const { user } = useAuth();
  const [reports, setReports] = useState([]);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [targetType, setTargetType] = useState(0);
  const [targetId, setTargetId] = useState('');
  const [reason, setReason] = useState('');

  useEffect(() => {
    api.getMyReports()
      .then((data) => setReports(data))
      .catch((err) => setError(err.message));
  }, []);

  async function handleSubmit(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      await api.createReport({ targetType: parseInt(targetType), targetId: targetId.trim(), reason: reason.trim() });
      setTargetId('');
      setReason('');
      const data = await api.getMyReports();
      setReports(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Reports</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Report a game or user to the administrators.
          </p>
          {error && <div className="alert alert-error">{error}</div>}

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 300px', gap: 24 }}>
            <div>
              <h2 style={{ marginTop: 0 }}>My Reports</h2>
              {reports.length === 0 && (
                <p style={{ color: '#9a9aa6' }}>You haven't submitted any reports.</p>
              )}
              {reports.map((r) => (
                <div key={r.id} style={{
                  padding: 16,
                  border: '1px solid var(--border)',
                  borderRadius: '10px',
                  marginBottom: 12,
                  background: 'var(--bg-dark)'
                }}>
                  <div style={{ fontWeight: 600, fontSize: 1.05 }}>{r.targetId}</div>
                  <div style={{ fontSize: 0.85, color: '#9a9aa6', marginTop: 4 }}>
                    {r.reason}
                  </div>
                  <div style={{ marginTop: 8, fontSize: 0.85, color: '#9a9aa6' }}>
                    Status: {r.status} &bull; {new Date(r.createdAt).toLocaleDateString()}
                  </div>
                </div>
              ))}
            </div>

            <div style={{ borderLeft: '1px solid var(--border)', paddingLeft: 24 }}>
              <h2 style={{ marginTop: 0 }}>Submit Report</h2>
              <form className="form-stack" onSubmit={handleSubmit}>
                <div className="form-group">
                  <label>Report Against</label>
                  <select value={targetType} onChange={(e) => setTargetType(e.target.value)}>
                    <option value="0">Game</option>
                    <option value="1">User</option>
                  </select>
                </div>
                <div className="form-group">
                  <label>Target ID</label>
                  <input
                    type="text"
                    value={targetId}
                    onChange={(e) => setTargetId(e.target.value)}
                    required
                    placeholder="ID of the game or user"
                  />
                </div>
                <div className="form-group">
                  <label>Reason</label>
                  <textarea
                    value={reason}
                    onChange={(e) => setReason(e.target.value)}
                    required
                    rows={4}
                    maxLength={1000}
                  />
                </div>
                <button type="submit" className="btn btn-primary" disabled={submitting}>
                  {submitting ? 'Submitting...' : 'Submit Report'}
                </button>
              </form>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
