import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { Team } from '../types';
import { formatDate } from '../utils/format';
import { PlusIcon, UsersIcon } from '../components/Icons';
import { EmptyState, ErrorAlert, PageHeader, PageLoader } from '../components/ui';

export default function TeamsPage() {
  const [teams, setTeams] = useState<Team[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [leavingId, setLeavingId] = useState<string | null>(null);
  const [name, setName] = useState('');
  const [createCode, setCreateCode] = useState('');
  const [joinCode, setJoinCode] = useState('');
  const [newTeamCode, setNewTeamCode] = useState('');

  function load() {
    setLoading(true);
    return api.getMyTeams()
      .then(setTeams)
      .catch((err: Error) => setError(err.message))
      .finally(() => setLoading(false));
  }

  useEffect(() => { load(); }, []);

  async function handleCreate(event: React.FormEvent) {
    event.preventDefault();
    setError('');
    setSubmitting(true);

    try {
      const team = await api.createTeam({ name, joinCode: createCode });
      setNewTeamCode(team.joinCode);
      setName('');
      setCreateCode('');
      await load();
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setSubmitting(false);
    }
  }

  async function handleJoin(event: React.FormEvent) {
    event.preventDefault();
    setError('');
    setSubmitting(true);

    try {
      await api.joinTeam({ joinCode });
      setJoinCode('');
      await load();
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setSubmitting(false);
    }
  }

  async function handleLeave(team: Team) {
    if (!window.confirm(`Leave "${team.name}"?`)) return;
    setLeavingId(team.id);
    setError('');

    try {
      await api.leaveTeam(team.id);
      setTeams((current) => current.filter((item) => item.id !== team.id));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLeavingId(null);
    }
  }

  if (loading) {
    return <PageLoader label="Loading teams…" />;
  }

  return (
    <div className="mx-auto max-w-5xl px-4 py-10 sm:px-6 lg:px-8">
      <PageHeader
        eyebrow="Play together"
        title="Teams"
        subtitle="Create a team with a join code, or join one a friend shared with you. Team members can tackle rooms together."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      <div className="grid gap-5 md:grid-cols-2">
        <form onSubmit={handleCreate} className="card space-y-4">
          <div className="flex items-center gap-2">
            <PlusIcon className="h-5 w-5 text-emerald-400" />
            <h2 className="text-base font-semibold text-white">Create a team</h2>
          </div>

          <div>
            <label htmlFor="teamName" className="label">Team name</label>
            <input
              id="teamName"
              className="input"
              value={name}
              onChange={(e) => setName(e.target.value)}
              placeholder="The Night Owls"
              required
              maxLength={100}
            />
          </div>
          <div>
            <label htmlFor="teamCode" className="label">Join code</label>
            <input
              id="teamCode"
              className="input uppercase"
              value={createCode}
              onChange={(e) => setCreateCode(e.target.value.toUpperCase())}
              placeholder="NIGHTOWLS"
              required
              maxLength={50}
            />
            <p className="mt-1 text-xs text-zinc-500">Friends use this code to join your team.</p>
          </div>
          <button type="submit" className="btn-primary w-full" disabled={submitting}>
            Create team
          </button>
          {newTeamCode && (
            <p className="alert-success">
              Team created. Share this join code: <strong>{newTeamCode}</strong>
            </p>
          )}
        </form>

        <form onSubmit={handleJoin} className="card space-y-4">
          <div className="flex items-center gap-2">
            <UsersIcon className="h-5 w-5 text-sky-400" />
            <h2 className="text-base font-semibold text-white">Join a team</h2>
          </div>

          <div>
            <label htmlFor="joinCode" className="label">Join code</label>
            <input
              id="joinCode"
              className="input uppercase"
              value={joinCode}
              onChange={(e) => setJoinCode(e.target.value.toUpperCase())}
              placeholder="Enter the code you were given"
              required
            />
          </div>
          <button type="submit" className="btn-secondary w-full" disabled={submitting}>
            Join team
          </button>
        </form>
      </div>

      <section className="mt-10">
        <h2 className="mb-4 text-lg font-semibold text-white">Your teams</h2>

        {teams.length === 0 ? (
          <EmptyState
            icon={<UsersIcon className="h-5 w-5" />}
            title="No teams yet"
            description="Create a team or join one with a code to play together."
          />
        ) : (
          <div className="grid gap-4 sm:grid-cols-2">
            {teams.map((team) => (
              <article key={team.id} className="card">
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <h3 className="text-base font-semibold text-white">{team.name}</h3>
                    <p className="mt-0.5 text-xs text-zinc-500">Created {formatDate(team.createdAt)}</p>
                  </div>
                  {team.isOwner && <span className="badge-violet">Owner</span>}
                </div>

                <div className="mt-4 flex items-center justify-between gap-2 border-t border-white/5 pt-4">
                  <div className="text-sm">
                    <span className="font-mono font-semibold tracking-wider text-emerald-300">
                      {team.joinCode}
                    </span>
                    <span className="ml-3 text-xs text-zinc-500">
                      {team.memberCount} member{team.memberCount === 1 ? '' : 's'}
                    </span>
                  </div>
                  <button
                    type="button"
                    className="btn-ghost btn-sm"
                    onClick={() => handleLeave(team)}
                    disabled={leavingId === team.id}
                  >
                    Leave
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
