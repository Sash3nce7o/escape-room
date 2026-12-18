import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../api/client';
import type { Category, Difficulty, GamePayload, GameStatus } from '../types';
import { ArrowLeftIcon, BookOpenIcon, SparklesIcon } from '../components/Icons';
import { ErrorAlert, PageHeader, PageLoader } from '../components/ui';

const EMPTY_FORM: GamePayload = {
  title: '',
  description: '',
  story: '',
  coverImageUrl: '',
  difficulty: 'Easy',
  status: 'Draft',
  timeLimitMinutes: 15,
  categoryId: '',
};

export default function GameFormPage() {
  const { id } = useParams<{ id: string }>();
  const isEdit = Boolean(id);
  const navigate = useNavigate();

  const [form, setForm] = useState<GamePayload>(EMPTY_FORM);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    let cancelled = false;

    Promise.all([
      api.getCategories(),
      isEdit && id ? api.getGame(id) : Promise.resolve(null),
    ])
      .then(([cats, game]) => {
        if (cancelled) return;
        setCategories(cats);
        if (game) {
          setForm({
            title: game.title,
            description: game.description,
            story: game.story ?? '',
            coverImageUrl: game.coverImageUrl ?? '',
            difficulty: game.difficulty,
            status: game.status,
            timeLimitMinutes: game.timeLimitMinutes,
            categoryId: game.categoryId,
          });
        } else if (cats.length > 0) {
          setForm((current) => ({ ...current, categoryId: cats[0].id }));
        }
      })
      .catch((err: Error) => {
        if (!cancelled) setError(err.message);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [id, isEdit]);

  function setField<K extends keyof GamePayload>(key: K, value: GamePayload[K]) {
    setForm((current) => ({ ...current, [key]: value }));
  }

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();
    setError('');
    setSubmitting(true);

    try {
      const saved = isEdit && id
        ? await api.updateGame(id, form)
        : await api.createGame(form);

      navigate(`/games/${saved.id}/puzzles`, {
        state: { message: isEdit ? 'Game updated.' : 'Game created. Now add the puzzles and their answers.' },
      });
    } catch (err) {
      setError((err as Error).message || 'Could not save the game.');
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <PageLoader label="Loading editor…" />;
  }

  return (
    <div className="mx-auto max-w-3xl px-4 py-10 sm:px-6 lg:px-8">
      <Link to="/games/mine" className="mb-6 inline-flex items-center gap-1.5 text-sm text-zinc-400 hover:text-zinc-200">
        <ArrowLeftIcon className="h-4 w-4" />
        Back to my games
      </Link>

      <PageHeader
        eyebrow="Author studio"
        title={isEdit ? 'Edit game' : 'Create a game'}
        subtitle="Set the scene, write the story that hides the clues, then add puzzles that depend on it."
      />

      {error && <div className="mb-6"><ErrorAlert message={error} /></div>}

      <form onSubmit={handleSubmit} className="space-y-6">
        <section className="card space-y-4">
          <h2 className="text-sm font-bold uppercase tracking-[0.15em] text-zinc-300">Basics</h2>

          <div>
            <label htmlFor="title" className="label">Title</label>
            <input
              id="title"
              className="input"
              value={form.title}
              onChange={(e) => setField('title', e.target.value)}
              placeholder="The Midnight Heist"
              required
              maxLength={200}
            />
          </div>

          <div>
            <label htmlFor="description" className="label">Short description</label>
            <textarea
              id="description"
              className="input min-h-24 resize-y"
              value={form.description}
              onChange={(e) => setField('description', e.target.value)}
              placeholder="A one-paragraph pitch shown on the catalog card."
              required
              maxLength={2500}
            />
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div>
              <label htmlFor="category" className="label">Category</label>
              <select
                id="category"
                className="input"
                value={form.categoryId}
                onChange={(e) => setField('categoryId', e.target.value)}
                required
              >
                <option value="" disabled>Select a category</option>
                {categories.map((category) => (
                  <option key={category.id} value={category.id}>{category.name}</option>
                ))}
              </select>
            </div>

            <div>
              <label htmlFor="difficulty" className="label">Difficulty</label>
              <select
                id="difficulty"
                className="input"
                value={form.difficulty}
                onChange={(e) => setField('difficulty', e.target.value as Difficulty)}
              >
                <option value="Easy">Easy</option>
                <option value="Medium">Medium</option>
                <option value="Hard">Hard</option>
              </select>
            </div>

            <div>
              <label htmlFor="timeLimit" className="label">Time limit (minutes)</label>
              <input
                id="timeLimit"
                type="number"
                min={0}
                max={240}
                className="input"
                value={form.timeLimitMinutes}
                onChange={(e) => setField('timeLimitMinutes', Number(e.target.value))}
              />
              <p className="mt-1 text-xs text-zinc-500">Set to 0 for no time limit.</p>
            </div>

            <div>
              <label htmlFor="status" className="label">Status</label>
              <select
                id="status"
                className="input"
                value={form.status}
                onChange={(e) => setField('status', e.target.value as GameStatus)}
              >
                <option value="Draft">Draft</option>
                <option value="PendingReview">Pending review</option>
                <option value="Unpublished">Unpublished</option>
              </select>
            </div>
          </div>

          <div>
            <label htmlFor="cover" className="label">Cover image URL (optional)</label>
            <input
              id="cover"
              type="url"
              className="input"
              value={form.coverImageUrl ?? ''}
              onChange={(e) => setField('coverImageUrl', e.target.value)}
              placeholder="https://example.com/cover.jpg"
            />
          </div>
        </section>

        <section className="card space-y-3">
          <div className="flex items-center gap-2">
            <BookOpenIcon className="h-5 w-5 text-amber-300" />
            <h2 className="text-sm font-bold uppercase tracking-[0.15em] text-amber-300">
              Story (the source of the clues)
            </h2>
          </div>
          <p className="text-xs leading-relaxed text-zinc-500">
            Write the narrative players read before and during the game. Embed the exact numbers,
            names, sequences, and formulas that answer the puzzles. Players who read carefully
            should be able to solve every puzzle from the story alone.
          </p>
          <textarea
            className="input min-h-64 resize-y leading-7"
            value={form.story ?? ''}
            onChange={(e) => setField('story', e.target.value)}
            placeholder="At midnight, the detective arrives to find… The safe code is the sum of twelve diamonds and fifteen rubies. The visitor log reads 2, 4, 6, 8…"
            maxLength={2500}
          />
          <div className="flex items-center justify-between text-xs text-zinc-500">
            <span className="inline-flex items-center gap-1.5">
              <SparklesIcon className="h-3.5 w-3.5" />
              Every puzzle answer should appear somewhere in the story.
            </span>
            <span>{(form.story ?? '').length}/2500</span>
          </div>
        </section>

        <div className="flex flex-wrap items-center gap-3">
          <button type="submit" className="btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save changes' : 'Create game'}
          </button>
          <Link to="/games/mine" className="btn-secondary">Cancel</Link>
        </div>
      </form>
    </div>
  );
}
