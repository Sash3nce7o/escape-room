import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { Hint, HintPayload, Puzzle } from '../types';
import { ArrowLeftIcon, EyeIcon, TrashIcon } from '../components/Icons';
import { ErrorAlert, PageHeader, PageLoader } from '../components/ui';

export default function HintFormPage() {
  const { gameId, puzzleId, hintId } = useParams<{ gameId: string; puzzleId: string; hintId: string }>();
  const navigate = useNavigate();
  const isEdit = Boolean(hintId);

  const [puzzle, setPuzzle] = useState<Puzzle | null>(null);
  const [hints, setHints] = useState<Hint[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [deletingId, setDeletingId] = useState<string | null>(null);
  const [form, setForm] = useState<Omit<HintPayload, 'puzzleId'>>({
    text: '',
    penaltyPoints: 10,
    order: 1,
  });

  useEffect(() => {
    if (!gameId || !puzzleId) return;
    let cancelled = false;

    api.getPuzzles(gameId)
      .then(async (puzzles) => {
        const current = puzzles.find((item) => item.id === puzzleId) ?? null;
        if (cancelled) return;
        setPuzzle(current);

        const existingHints = current ? await api.getHints(puzzleId) : [];
        if (cancelled) return;
        setHints(existingHints);

        const hint = isEdit ? existingHints.find((item) => item.id === hintId) : undefined;
        if (hint) {
          setForm({ text: hint.text, penaltyPoints: hint.penaltyPoints, order: hint.order });
        } else {
          setForm((currentForm) => ({
            ...currentForm,
            order: Math.max(0, ...existingHints.map((item) => item.order)) + 1,
          }));
        }
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => { cancelled = true; };
  }, [gameId, puzzleId, hintId, isEdit]);

  function setField<K extends keyof Omit<HintPayload, 'puzzleId'>>(
    key: K,
    value: Omit<HintPayload, 'puzzleId'>[K],
  ) {
    setForm((current) => ({ ...current, [key]: value }));
  }

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    if (!gameId || !puzzleId) return;

    setError('');
    setSubmitting(true);

    try {
      const payload: HintPayload = { ...form, puzzleId };
      if (isEdit && hintId) {
        await api.updateHint(hintId, payload);
      } else {
        await api.createHint(payload);
      }
      navigate(`/games/${gameId}/puzzles`);
    } catch (err) {
      setError((err as Error).message || 'Could not save the hint.');
    } finally {
      setSubmitting(false);
    }
  }

  async function handleDelete(id: string) {
    if (!window.confirm('Delete this hint?')) return;
    setDeletingId(id);
    setError('');

    try {
      await api.deleteHint(id);
      setHints((current) => current.filter((item) => item.id !== id));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setDeletingId(null);
    }
  }

  if (loading) {
    return <PageLoader label="Loading hint editor…" />;
  }

  return (
    <div className="mx-auto max-w-3xl px-4 py-10 sm:px-6 lg:px-8">
      <Link to={`/games/${gameId}/puzzles`} className="mb-6 inline-flex items-center gap-1.5 text-sm text-zinc-400 hover:text-zinc-200">
        <ArrowLeftIcon className="h-4 w-4" />
        Back to puzzles
      </Link>

      <PageHeader
        eyebrow={puzzle ? `Puzzle ${puzzle.order} · ${puzzle.title}` : 'Puzzle hints'}
        title={isEdit ? 'Edit hint' : 'New hint'}
        subtitle="A good hint points to the exact part of the story without giving away the answer outright."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      {puzzle && (
        <div className="surface mb-6 p-5">
          <p className="label">Puzzle question</p>
          <p className="text-sm text-zinc-300">{puzzle.question}</p>
        </div>
      )}

      <form onSubmit={handleSubmit} className="card space-y-4">
        <div>
          <label htmlFor="text" className="label">Hint text</label>
          <textarea
            id="text"
            className="input min-h-28 resize-y"
            value={form.text}
            onChange={(e) => setField('text', e.target.value)}
            placeholder="Re-read the note beside the drawer — it names the twelve diamonds and fifteen rubies."
            required
            maxLength={500}
          />
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <div>
            <label htmlFor="order" className="label">Order</label>
            <input
              id="order"
              type="number"
              min={1}
              className="input"
              value={form.order}
              onChange={(e) => setField('order', Number(e.target.value))}
              required
            />
          </div>
          <div>
            <label htmlFor="penalty" className="label">Point penalty</label>
            <input
              id="penalty"
              type="number"
              min={0}
              max={1000}
              className="input"
              value={form.penaltyPoints}
              onChange={(e) => setField('penaltyPoints', Number(e.target.value))}
              required
            />
          </div>
        </div>

        <div className="flex flex-wrap gap-3 pt-2">
          <button type="submit" className="btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save hint' : 'Create hint'}
          </button>
          <Link to={`/games/${gameId}/puzzles`} className="btn-secondary">Cancel</Link>
        </div>
      </form>

      {hints.length > 0 && (
        <section className="mt-6 card">
          <div className="mb-4 flex items-center gap-2">
            <EyeIcon className="h-4 w-4 text-zinc-400" />
            <h2 className="text-sm font-semibold text-zinc-200">Existing hints</h2>
          </div>
          <div className="space-y-3">
            {hints.map((hint) => (
              <div key={hint.id} className="flex flex-wrap items-center justify-between gap-2 rounded-xl border border-white/10 bg-zinc-900/40 p-3">
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="badge-amber">Hint {hint.order}</span>
                    <span className="text-xs text-zinc-500">−{hint.penaltyPoints} pts</span>
                  </div>
                  <p className="mt-1.5 text-sm text-zinc-300">{hint.text}</p>
                </div>
                <div className="flex gap-2">
                  <Link to={`/games/${gameId}/puzzles/${puzzleId}/hints/${hint.id}/edit`} className="btn-secondary btn-sm">
                    Edit
                  </Link>
                  <button
                    type="button"
                    className="btn-danger btn-sm"
                    onClick={() => handleDelete(hint.id)}
                    disabled={deletingId === hint.id}
                  >
                    <TrashIcon className="h-3.5 w-3.5" />
                    {deletingId === hint.id ? '…' : 'Delete'}
                  </button>
                </div>
              </div>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}
