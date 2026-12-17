import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { api } from '../api/client';

export default function CreateGamePage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const { id } = useParams();
  const isEdit = !!id;

  const [game, setGame] = useState({
    title: '',
    description: '',
    coverImageUrl: '',
    difficulty: 'Easy',
    status: 'Draft',
    timeLimitMinutes: 15,
    categoryId: ''
  });
  const [categories, setCategories] = useState([]);
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    api.getCategories()
      .then((data) => { setCategories(data); setLoading(false); })
      .catch(() => { setLoading(false); });

    if (isEdit && id) {
      api.getGame(id)
        .then((data) => {
          setGame({
            title: data.title,
            description: data.description,
            coverImageUrl: data.coverImageUrl || '',
            difficulty: data.difficulty,
            status: data.status,
            timeLimitMinutes: data.timeLimitMinutes,
            categoryId: data.categoryId
          });
        });
    }
  }, [isEdit, id]);

  async function handleSubmit(event) {
    event.preventDefault();
    setSubmitting(true);
    setError('');

    try {
      if (isEdit && id) {
        await api.updateGame(id, game);
      } else {
        await api.createGame(game);
      }
      navigate('/games/mine');
    } catch (err) {
      setError(err.message);
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading...</div></div>;
  }

  return (
    <div className="page">
      <section className="panel">
        <div className="panel-body">
          <h1>{isEdit ? 'Edit Game' : 'Create Escape Room'}</h1>
          <p style={{ color: '#c5c5ce', marginBottom: 24 }}>
            {isEdit ? 'Modify your game below.' : 'Create a new escape room with puzzles and hints.'}
          </p>
          {error && <div className="alert alert-error">{error}</div>}
          <form className="form-stack" onSubmit={handleSubmit}>
            <div className="form-row">
              <div className="form-group">
                <label>Title</label>
                <input
                  type="text"
                  value={game.title}
                  onChange={(e) => setGame({ ...game, title: e.target.value })}
                  required
                  maxLength={200}
                />
              </div>
              <div className="form-group">
                <label>Difficulty</label>
                <select value={game.difficulty} onChange={(e) => setGame({ ...game, difficulty: e.target.value })}>
                  <option value="Easy">Easy</option>
                  <option value="Medium">Medium</option>
                  <option value="Hard">Hard</option>
                </select>
              </div>
              <div className="form-group">
                <label>Status</label>
                <select value={game.status} onChange={(e) => setGame({ ...game, status: e.target.value })}>
                  <option value="Draft">Draft</option>
                  <option value="Published">Published</option>
                </select>
              </div>
            </div>
            <div className="form-row">
              <div className="form-group" style={{ flex: 1 }}>
                <label>Description</label>
                <textarea
                  value={game.description}
                  onChange={(e) => setGame({ ...game, description: e.target.value })}
                  required
                  maxLength={2500}
                  rows={4}
                />
              </div>
              <div className="form-group">
                <label>Cover Image URL</label>
                <input
                  type="url"
                  value={game.coverImageUrl}
                  onChange={(e) => setGame({ ...game, coverImageUrl: e.target.value })}
                  maxLength={1000}
                  placeholder="https://example.com/cover.jpg"
                />
              </div>
              <div className="form-group">
                <label>Category</label>
                <select value={game.categoryId} onChange={(e) => setGame({ ...game, categoryId: e.target.value })}>
                  <option value="">Select category</option>
                  {categories.map((c) => (
                    <option key={c.id} value={c.id}>{c.name}</option>
                  ))}
                </select>
              </div>
            </div>
            <div className="form-group">
              <label>Time Limit (minutes)</label>
              <input
                type="number"
                value={game.timeLimitMinutes}
                onChange={(e) => setGame({ ...game, timeLimitMinutes: parseInt(e.target.value) || 15 })}
                min={1}
                max={1440}
              />
            </div>
            <button type="submit" className="btn btn-primary" disabled={submitting}>
              {submitting ? 'Saving...' : (isEdit ? 'Update Game' : 'Create Game')}
            </button>
          </form>
        </div>
      </section>
    </div>
  );
}
