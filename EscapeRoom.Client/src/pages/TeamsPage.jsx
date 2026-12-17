import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { api } from '../api/client';

export default function TeamsPage() {
  const { user } = useAuth();
  const [teams, setTeams] = useState([]);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [joinCode, setJoinCode] = useState('');
  const [newName, setNewName] = useState('');
  const [newCode, setNewCode] = useState('');

  useEffect(() => {
    api.getMyTeams()
      .then((data) => setTeams(data))
      .catch((err) => setError(err.message));
  }, []);

  async function handleCreate(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      await api.createTeam({ name: newName, joinCode: newCode });
      setNewName('');
      setNewCode('');
      const data = await api.getMyTeams();
      setTeams(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  async function handleJoin(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      await api.joinTeam({ joinCode: joinCode });
      setJoinCode('');
      const data = await api.getMyTeams();
      setTeams(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  async function handleLeave(teamId) {
    if (!confirm('Leave this team?')) return;
    try {
      await api.leaveTeam(teamId);
      setTeams(teams.filter((t) => t.id !== teamId));
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>Teams</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            Play escape rooms with friends. Create a team or join one with a code.
          </p>
          {error && <div className="alert alert-error">{error}</div>}

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 300px', gap: 24 }}>
            <div>
              <h2 style={{ marginTop: 0 }}>My Teams</h2>
              {teams.length === 0 && (
                <p style={{ color: '#9a9aa6' }}>You are not a member of any team.</p>
              )}
              {teams.map((team) => (
                <div key={team.id} style={{
                  padding: 16,
                  border: '1px solid var(--border)',
                  borderRadius: '10px',
                  marginBottom: 12,
                  background: 'var(--bg-dark)'
                }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <div>
                      <div style={{ fontWeight: 700, fontSize: 1.1 }}>{team.name}</div>
                      <div style={{ fontSize: 0.85, color: '#9a9aa6' }}>Join code: {team.joinCode}</div>
                      <div style={{ fontSize: 0.85, color: '#9a9aa6' }}>{team.memberCount} member{team.memberCount === 1 ? '' : 's'}</div>
                    </div>
                    <button
                      type="button"
                      className="btn btn-danger"
                      onClick={() => handleLeave(team.id)}
                      style={{ padding: '6px 14px', fontSize: '0.85rem' }}
                    >
                      Leave
                    </button>
                  </div>
                </div>
              ))}
            </div>

            <div style={{ borderLeft: '1px solid var(--border)', paddingLeft: 24 }}>
              <h2 style={{ marginTop: 0 }}>Create Team</h2>
              <form className="form-stack" onSubmit={handleCreate}>
                <div className="form-group">
                  <label>Team Name</label>
                  <input
                    type="text"
                    value={newName}
                    onChange={(e) => setNewName(e.target.value)}
                    required
                    maxLength={100}
                  />
                </div>
                <div className="form-group">
                  <label>Join Code</label>
                  <input
                    type="text"
                    value={newCode}
                    onChange={(e) => setNewCode(e.target.value)}
                    required
                    maxLength={12}
                    placeholder="ABCD12"
                  />
                </div>
                <button type="submit" className="btn btn-primary" disabled={submitting}>
                  {submitting ? 'Creating...' : 'Create Team'}
                </button>
              </form>

              <div style={{ marginTop: 24 }}>
                <h2 style={{ marginTop: 0 }}>Join Team</h2>
                <form className="form-stack" onSubmit={handleJoin}>
                  <div className="form-group">
                    <label>Join Code</label>
                    <input
                      type="text"
                      value={joinCode}
                      onChange={(e) => setJoinCode(e.target.value)}
                      required
                      maxLength={12}
                      placeholder="Enter team code"
                    />
                  </div>
                  <button type="submit" className="btn btn-outline" disabled={submitting}>
                    {submitting ? 'Joining...' : 'Join Team'}
                  </button>
                </form>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
