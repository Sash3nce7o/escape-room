import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { api } from '../api/client';
import { useAuth } from '../context/AuthContext';

export default function CatalogPage() {
  const [games, setGames] = useState([]);
  const [categories, setCategories] = useState([]);
  const [searchInput, setSearchInput] = useState('');
  const [search, setSearch] = useState('');
  const [categoryId, setCategoryId] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [startingId, setStartingId] = useState(null);
  const { user } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    let cancelled = false;

    api.getCategories()
      .then((data) => {
        if (!cancelled) {
          setCategories(data);
        }
      })
      .catch(() => {});

    return () => {
      cancelled = true;
    };
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    api.getGames({ search, categoryId })
      .then((data) => {
        if (!cancelled) {
          setGames(data);
          setError('');
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setError(err.message);
        }
      })
      .finally(() => {
        if (!cancelled) {
          setLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [search, categoryId]);

  function handleSearch(event) {
    event.preventDefault();
    setSearch(searchInput.trim());
  }

  async function handleStart(gameId) {
    if (!user) {
      navigate('/login');
      return;
    }

    setStartingId(gameId);
    setError('');

    try {
      const session = await api.startSession(gameId);
      navigate(`/play/${session.id}`);
    } catch (err) {
      setError(err.message);
    } finally {
      setStartingId(null);
    }
  }

  return (
    <div className="page">
      <section className="hero">
        <div>
          <p className="eyebrow">Virtual Escape Rooms</p>
          <h1>Pick a room. Beat the clock.</h1>
          <p className="hero-text">
            Solve puzzles, spend hints wisely, and escape before time runs out.
          </p>
        </div>
        {!user && (
          <div className="hero-actions">
            <Link to="/register" className="btn btn-light">Create account</Link>
            <Link to="/login" className="btn btn-outline-light">Log in to play</Link>
          </div>
        )}
      </section>

      <section className="panel filters-panel">
        <form className="filters" onSubmit={handleSearch}>
          <input
            type="search"
            placeholder="Search games..."
            value={searchInput}
            onChange={(event) => setSearchInput(event.target.value)}
          />
          <select value={categoryId} onChange={(event) => setCategoryId(event.target.value)}>
            <option value="">All categories</option>
            {categories.map((category) => (
              <option key={category.id} value={category.id}>{category.name}</option>
            ))}
          </select>
          <button type="submit" className="btn btn-primary">Search</button>
        </form>
      </section>

      {error && <div className="alert alert-error">{error}</div>}
      {loading && <div className="page-loading">Loading games...</div>}

      {!loading && !error && games.length === 0 && (
        <div className="empty-state">
          <h2>No games found</h2>
          <p>Try another search or category.</p>
        </div>
      )}

      <section className="game-grid">
        {games.map((game) => (
          <article key={game.id} className="game-card">
            <div className="game-card-top">
              <span className="badge badge-category">{game.categoryName}</span>
              <span className={`badge badge-${game.difficulty.toLowerCase()}`}>{game.difficulty}</span>
            </div>
            <h2>{game.title}</h2>
            <p className="game-description">{game.description}</p>
            <div className="game-meta">
              <span>{game.timeLimitMinutes} min</span>
              <span>{game.puzzleCount} puzzles</span>
            </div>
            <div className="game-card-footer">
              <span className="author">by {game.authorName}</span>
              {game.puzzleCount > 0 ? (
                <button
                  type="button"
                  className="btn btn-primary"
                  onClick={() => handleStart(game.id)}
                  disabled={startingId === game.id}
                >
                  {startingId === game.id ? 'Starting...' : (user ? 'Play' : 'Log in to play')}
                </button>
              ) : (
                <span className="muted">No puzzles yet</span>
              )}
            </div>
          </article>
        ))}
      </section>
    </div>
  );
}
