import { useEffect, useState } from 'react';
import { api } from '../api/client';
import type { GameSummary, Report, ReportPayload, ReportStatus } from '../types';
import { useAuth } from '../context/AuthContext';
import { formatDate, reportStatusBadgeClass } from '../utils/format';
import { FlagIcon, PlusIcon } from '../components/Icons';
import { EmptyState, ErrorAlert, PageHeader, PageLoader } from '../components/ui';

const STATUSES: ReportStatus[] = ['Open', 'Resolved', 'Dismissed'];

export default function ReportsPage() {
  const { hasRole } = useAuth();
  const isAdmin = hasRole('Admin');

  const [reports, setReports] = useState<Report[]>([]);
  const [games, setGames] = useState<GameSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [form, setForm] = useState<ReportPayload>({
    targetType: 'Game',
    targetId: '',
    reason: '',
  });

  function load() {
    setLoading(true);
    const request = isAdmin ? api.getAllReports() : api.getMyReports();

    return request
      .then(setReports)
      .catch((err: Error) => setError(err.message))
      .finally(() => setLoading(false));
  }

  useEffect(() => { load(); }, [isAdmin]);

  useEffect(() => {
    api.getGames().then((data) => {
      setGames(data);
      setForm((current) => ({ ...current, targetId: data[0]?.id ?? '' }));
    }).catch(() => {});
  }, []);

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError('');
    setSubmitting(true);

    try {
      await api.createReport(form);
      setForm((current) => ({ ...current, reason: '' }));
      await load();
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setSubmitting(false);
    }
  }

  async function handleStatus(report: Report, status: ReportStatus) {
    setError('');
    try {
      await api.updateReportStatus(report.id, status);
      setReports((current) => current.map((item) => item.id === report.id ? { ...item, status } : item));
    } catch (err) {
      setError((err as Error).message);
    }
  }

  if (loading) {
    return <PageLoader label="Loading reports…" />;
  }

  return (
    <div className="mx-auto max-w-5xl px-4 py-10 sm:px-6 lg:px-8">
      <PageHeader
        eyebrow="Community"
        title={isAdmin ? 'Reports · Moderation' : 'Reports'}
        subtitle="Flag a game or player that breaks the rules. Admins can review and resolve reports here."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {!isAdmin && (
        <form onSubmit={handleSubmit} className="card mb-8 space-y-4">
          <div className="flex items-center gap-2">
            <PlusIcon className="h-5 w-5 text-emerald-400" />
            <h2 className="text-base font-semibold text-white">Submit a report</h2>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div>
              <label htmlFor="targetType" className="label">Report type</label>
              <select
                id="targetType"
                className="input"
                value={form.targetType}
                onChange={(e) => {
                  const targetType = e.target.value as ReportPayload['targetType'];
                  setForm({ targetType, targetId: '', reason: '' });
                }}
              >
                <option value="Game">Game</option>
                <option value="User">User</option>
              </select>
            </div>
            <div>
              <label htmlFor="targetId" className="label">
                {form.targetType === 'Game' ? 'Game' : 'User ID'}
              </label>
              {form.targetType === 'Game' ? (
                <select
                  id="targetId"
                  className="input"
                  value={form.targetId}
                  onChange={(e) => setForm((current) => ({ ...current, targetId: e.target.value }))}
                  required
                >
                  <option value="" disabled>Select a game</option>
                  {games.map((game) => (
                    <option key={game.id} value={game.id}>{game.title}</option>
                  ))}
                </select>
              ) : (
                <input
                  id="targetId"
                  className="input"
                  value={form.targetId}
                  onChange={(e) => setForm((current) => ({ ...current, targetId: e.target.value }))}
                  placeholder="User ID"
                  required
                />
              )}
            </div>
          </div>

          <div>
            <label htmlFor="reason" className="label">Reason</label>
            <textarea
              id="reason"
              className="input min-h-24 resize-y"
              value={form.reason}
              onChange={(e) => setForm((current) => ({ ...current, reason: e.target.value }))}
              placeholder="Describe the problem clearly."
              required
            />
          </div>

          <button type="submit" className="btn-primary" disabled={submitting}>
            {submitting ? 'Submitting…' : 'Submit report'}
          </button>
        </form>
      )}

      <section>
        <h2 className="mb-4 text-lg font-semibold text-white">
          {isAdmin ? 'All reports' : 'Your reports'}
        </h2>

        {reports.length === 0 ? (
          <EmptyState
            icon={<FlagIcon className="h-5 w-5" />}
            title="No reports"
            description={isAdmin ? 'There are no reports to review.' : 'You have not submitted any reports yet.'}
          />
        ) : (
          <div className="space-y-4">
            {reports.map((report) => (
              <article key={report.id} className="card">
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <div className="flex flex-wrap items-center gap-2">
                      <span className={reportStatusBadgeClass(report.status)}>{report.status}</span>
                      <span className="badge-zinc">{report.targetType}</span>
                    </div>
                    <p className="mt-3 text-sm leading-relaxed text-zinc-200">{report.reason}</p>
                    <p className="mt-2 text-xs text-zinc-500">
                      By {report.reporterEmail} · {formatDate(report.createdAt)}
                    </p>
                  </div>

                  {isAdmin && (
                    <div className="flex flex-wrap gap-2">
                      {STATUSES.map((status) => (
                        <button
                          key={status}
                          type="button"
                          className={report.status === status ? 'btn-primary btn-sm' : 'btn-secondary btn-sm'}
                          onClick={() => handleStatus(report, status)}
                        >
                          {status}
                        </button>
                      ))}
                    </div>
                  )}
                </div>
              </article>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
