import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';
import type { Category, GameSummary } from '../types';
import { difficultyBadgeClass } from '../utils/format';
import { ClockIcon, PuzzleIcon, SearchIcon, SparklesIcon } from '../components/Icons';
import { EmptyState, ErrorAlert } from '../components/ui';

export default function CatalogPage() {
  const [games, setGames] = useState<GameSummary[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState('');
  const [difficulty, setDifficulty] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    api
      .getCategories()
      .then(setCategories)
      .catch(() => {});
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    setError('');

    const timeout = window.setTimeout(() => {
      api
        .getGames({ search, categoryId, difficulty })
        .then((data) => {
          if (!cancelled) setGames(data);
        })
        .catch((err: Error) => {
          if (!cancelled) setError(err.message);
        })
        .finally(() => {
          if (!cancelled) setLoading(false);
        });
    }, 250);

    return () => {
      cancelled = true;
      window.clearTimeout(timeout);
    };
  }, [search, categoryId, difficulty]);

  const hasFilters = Boolean(search || categoryId || difficulty);

  return (
    <div className="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8">
      {/* Hero */}
      <section className="surface relative overflow-hidden px-6 py-12 sm:px-10 sm:py-16">
        <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(40rem_20rem_at_50%_-20%,rgba(52,211,153,0.18),transparent_70%)]" />
        <div className="relative mx-auto max-w-2xl text-center">
          <span className="badge-emerald mb-4">
            <SparklesIcon className="h-3.5 w-3.5" />
            Virtual escape rooms
          </span>
          <h1 className="text-4xl font-extrabold tracking-tight text-white sm:text-5xl">
            Pick a room.{' '}
            <span className="bg-gradient-to-r from-emerald-300 to-teal-400 bg-clip-text text-transparent">
              Beat the clock.
            </span>
          </h1>
          <p className="mx-auto mt-4 max-w-xl text-base text-zinc-400">
            Every room has a story, and every answer is hidden somewhere in it. Read closely,
            solve the puzzles, spend hints wisely, and escape before the timer hits zero.
          </p>
        </div>
      </section>

      {/* Filters */}
      <section className="mt-8 grid gap-3 sm:grid-cols-2 lg:grid-cols-[1fr_14rem_12rem_auto]">
        <div className="relative">
          <SearchIcon className="pointer-events-none absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-zinc-500" />
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Search rooms…"
            className="input pl-10"
            aria-label="Search games"
          />
        </div>
        <select
          value={categoryId}
          onChange={(e) => setCategoryId(e.target.value)}
          className="input"
          aria-label="Filter by category"
        >
          <option value="">All categories</option>
          {categories.map((category) => (
            <option key={category.id} value={category.id}>
              {category.name}
            </option>
          ))}
        </select>
        <select
          value={difficulty}
          onChange={(e) => setDifficulty(e.target.value)}
          className="input"
          aria-label="Filter by difficulty"
        >
          <option value="">All difficulties</option>
          <option value="Easy">Easy</option>
          <option value="Medium">Medium</option>
          <option value="Hard">Hard</option>
        </select>
        <button
          type="button"
          className="btn-secondary"
          disabled={!hasFilters}
          onClick={() => {
            setSearch('');
            setCategoryId('');
            setDifficulty('');
          }}
        >
          Clear filters
        </button>
      </section>

      {/* Results */}
      <section className="mt-8">
        {error && <ErrorAlert message={error} />}

        {loading ? (
          <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {Array.from({ length: 6 }).map((_, index) => (
              <div key={index} className="surface p-5">
                <div className="skeleton h-5 w-24" />
                <div className="skeleton mt-4 h-6 w-3/4" />
                <div className="skeleton mt-3 h-4 w-full" />
                <div className="skeleton mt-2 h-4 w-2/3" />
                <div className="skeleton mt-6 h-9 w-full" />
              </div>
            ))}
          </div>
        ) : games.length === 0 && !error ? (
          <EmptyState
            icon={<SearchIcon className="h-5 w-5" />}
            title="No rooms found"
            description="Try a different search term, category, or difficulty."
            action={
              hasFilters ? (
                <button
                  type="button"
                  className="btn-secondary btn-sm"
                  onClick={() => {
                    setSearch('');
                    setCategoryId('');
                    setDifficulty('');
                  }}
                >
                  Clear filters
                </button>
              ) : undefined
            }
          />
        ) : (
          <div className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {games.map((game) => (
              <Link
                key={game.id}
                to={`/games/${game.id}`}
                className="surface group flex flex-col p-5 transition-all duration-200 hover:-translate-y-0.5 hover:border-emerald-400/30 hover:shadow-xl hover:shadow-emerald-950/30"
              >
                <div className="flex items-center gap-2">
                  <span className="badge-sky">{game.categoryName}</span>
                  <span className={difficultyBadgeClass(game.difficulty)}>{game.difficulty}</span>
                </div>

                <h2 className="mt-3 text-lg font-semibold text-white transition-colors group-hover:text-emerald-300">
                  {game.title}
                </h2>
                <p className="mt-1.5 line-clamp-2 flex-1 text-sm leading-relaxed text-zinc-400">
                  {game.description}
                </p>

                <div className="mt-4 flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-zinc-500">
                  <span className="inline-flex items-center gap-1.5">
                    <ClockIcon className="h-3.5 w-3.5" />
                    {game.timeLimitMinutes} min
                  </span>
                  <span className="inline-flex items-center gap-1.5">
                    <PuzzleIcon className="h-3.5 w-3.5" />
                    {game.puzzleCount} puzzle{game.puzzleCount === 1 ? '' : 's'}
                  </span>
                </div>

                <div className="mt-4 flex items-center justify-between border-t border-white/5 pt-4">
                  <span className="truncate text-xs text-zinc-500">by {game.authorName}</span>
                  <span className="text-xs font-semibold text-emerald-400 opacity-0 transition-opacity group-hover:opacity-100">
                    View room →
                  </span>
                </div>
              </Link>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
