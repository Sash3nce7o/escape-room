import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { api } from '../api/client';

export default function CatalogPage() {
  const [games, setGames] = useState([]);
  const [categories, setCategories] = useState([]);
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState('');
  const [difficulty, setDifficulty] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let cancelled = false;

    api.getCategories()
      .then((data) => { if (!cancelled) setCategories(data); })
      .catch(() => {});

    loadGames();

    return () => { cancelled = true; };
  }, [search, categoryId, difficulty]);

  async function loadGames() {
    setLoading(true);
    setError('');

    try {
      const data = await api.getGames({ search, categoryId, difficulty });
      if (data) setGames(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  if (loading) {
    return (
      <div className="page">
        <div className="page-loading">Loading escape rooms...</div>
      </div>
    );
  }

  return (
    <div className="page">
      <section className="hero">
        <div className="hero-content">
          <p className="hero-eyebrow">Virtual Escape Rooms</p>
          <h1>Pick a room. Beat the clock.</h1>
          <p className="hero-text">
            Solve puzzles, spend hints wisely, and escape before time runs out. Play solo or with a team.
          </p>
        </div>
      </section>

      <section className="panel filters-panel">
        <div className="panel-body">
          <form className="form-row" onSubmit={(e) => e.preventDefault()}>
            <div className="form-group">
              <label>Search by title</label>
              <input
                type="search"
                placeholder="Search games..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
              />
            </div>
            <div className="form-group">
              <label>Category</label>
              <select value={categoryId} onChange={(e) => setCategoryId(e.target.value)}>
                <option value="">All categories</option>
                {categories.map((c) => (
                  <option key={c.id} value={c.id}>{c.name}</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Difficulty</label>
              <select value={difficulty} onChange={(e) => setDifficulty(e.target.value)}>
                <option value="">All difficulties</option>
                <option value="Easy">Easy</option>
                <option value="Medium">Medium</option>
                <option value="Hard">Hard</option>
              </select>
            </div>
            <div className="form-group" style={{ alignSelf: 'end' }}>
              <button type="button" className="btn btn-primary" onClick={loadGames}>
                Search
              </button>
            </div>
          </form>
        </div>
      </section>

      {error && <div className="alert alert-error">{error}</div>}

      {!error && games.length === 0 && (
        <div className="empty-state">
          <h2>No games found</h2>
          <p>Try another search, category, or difficulty.</p>
        </div>
      )}

      <section className="game-grid">
        {games.map((game) => (
          <article key={game.id} className="game-card">
            <div className="game-card-top">
              <span className="badge badge-category">{game.categoryName}</span>
              <span className={`badge badge-${game.difficulty.toLowerCase()}`}>{game.difficulty}</span>
            </div>
            <Link to={`/games/${game.id}`}>
              <h2>{game.title}</h2>
            </Link>
            <p className="game-description">{game.description}</p>
            <div className="game-meta">
              <span>{game.timeLimitMinutes} min</span>
              <span>{game.puzzleCount} puzzles</span>
            </div>
            <div className="game-card-footer">
              <span className="author">by {game.authorName}</span>
              <Link to={`/games/${game.id}`} className="btn btn-outline">
                View details
              </Link>
            </div>
          </article>
        ))}
      </section>
    </div>
  );
}
