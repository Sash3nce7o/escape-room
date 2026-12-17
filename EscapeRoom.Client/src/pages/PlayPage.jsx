import { useCallback, useEffect, useRef, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../api/client';

function formatSeconds(totalSeconds) {
  const safe = Math.max(0, totalSeconds);
  const minutes = String(Math.floor(safe / 60)).padStart(2, '0');
  const seconds = String(safe % 60).padStart(2, '0');
  return `${minutes}:${seconds}`;
}

export default function PlayPage() {
  const { sessionId } = useParams();
  const [session, setSession] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [answer, setAnswer] = useState('');
  const [feedback, setFeedback] = useState(null);
  const [submitting, setSubmitting] = useState(false);
  const [revealingHintId, setRevealingHintId] = useState(null);
  const [revealedHints, setRevealedHints] = useState({});
  const [now, setNow] = useState(Date.now());
  const expiryRequested = useRef(false);

  const loadSession = useCallback(async () => {
    try {
      const data = await api.getSession(sessionId);
      setSession(data);
    } catch (err) {
      setError(err.message);
    }
  }, [sessionId]);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    api.getSession(sessionId)
      .then((data) => {
        if (!cancelled) {
          setSession(data);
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
  }, [sessionId]);

  useEffect(() => {
    const timer = setInterval(() => setNow(Date.now()), 1000);
    return () => clearInterval(timer);
  }, []);

  useEffect(() => {
    if (session && session.status === 'Active' && session.expiresAt && now >= Date.parse(session.expiresAt) && !expiryRequested.current) {
      expiryRequested.current = true;
      loadSession();
    }
  }, [session, now, loadSession]);

  async function handleRevealHint(hintId) {
    setRevealingHintId(hintId);
    setError('');

    try {
      const hint = await api.revealHint(sessionId, hintId);
      setRevealedHints((current) => ({ ...current, [hintId]: hint.text }));
      await loadSession();
    } catch (err) {
      setFeedback({ type: 'error', text: err.message });
    } finally {
      setRevealingHintId(null);
    }
  }

  async function handleSubmitAnswer(event) {
    event.preventDefault();
    const trimmed = answer.trim();

    if (!trimmed) {
      setFeedback({ type: 'error', text: 'Enter an answer first.' });
      return;
    }

    setSubmitting(true);
    setError('');

    try {
      const result = await api.submitAnswer(sessionId, trimmed);

      if (result.isCorrect) {
        setFeedback({ type: 'success', text: result.sessionCompleted ? 'Correct! You escaped!' : 'Correct! Next puzzle unlocked.' });
        setAnswer('');
      } else {
        setFeedback({ type: 'error', text: 'Incorrect answer. Try again.' });
      }

      await loadSession();
    } catch (err) {
      setFeedback({ type: 'error', text: err.message });
    } finally {
      setSubmitting(false);
    }
  }

  if (loading) {
    return <div className="page"><div className="page-loading">Loading session...</div></div>;
  }

  if (!session) {
    return (
      <div className="page">
        <div className="alert alert-error">{error || 'Session not found.'}</div>
        <Link to="/" className="btn btn-outline">Back to catalog</Link>
      </div>
    );
  }

  if (session.status === 'Finished') {
    return (
      <div className="page play-page">
        <section className="panel result-card">
          <p className="eyebrow">Room cleared</p>
          <h1>You escaped {session.gameTitle}!</h1>
          <div className="result-stats">
            <div>
              <span className="stat-value">{session.score ?? 0}</span>
              <span className="stat-label">Score</span>
            </div>
            <div>
              <span className="stat-value">{session.hintsUsed ?? 0}</span>
              <span className="stat-label">Hints used</span>
            </div>
            <div>
              <span className="stat-value">{formatSeconds(session.completionTimeSeconds ?? 0)}</span>
              <span className="stat-label">Time</span>
            </div>
          </div>
          <Link to="/" className="btn btn-primary">Back to catalog</Link>
        </section>
      </div>
    );
  }

  if (session.status === 'Expired') {
    return (
      <div className="page play-page">
        <section className="panel result-card">
          <p className="eyebrow">Time is up</p>
          <h1>The room locked you in</h1>
          <p className="muted">Session for {session.gameTitle} expired. Start a new attempt from the catalog.</p>
          <Link to="/" className="btn btn-primary">Back to catalog</Link>
        </section>
      </div>
    );
  }

  const puzzle = session.currentPuzzle;
  const remainingSeconds = session.expiresAt ? Math.floor((Date.parse(session.expiresAt) - now) / 1000) : null;

  return (
    <div className="page play-page">
      <div className="play-header">
        <div>
          <p className="eyebrow">{session.gameTitle}</p>
          <h1>{puzzle ? puzzle.title : 'Puzzle'}</h1>
        </div>
        <div className={`timer ${remainingSeconds !== null && remainingSeconds <= 60 ? 'timer-urgent' : ''}`}>
          {remainingSeconds !== null ? formatSeconds(remainingSeconds) : 'No limit'}
        </div>
      </div>

      <div className="play-progress">
        <span>Puzzle {puzzle?.order} / {session.totalPuzzles}</span>
        <span>{puzzle?.points} points</span>
      </div>

      {puzzle ? (
        <>
          <section className="panel puzzle-panel">
            <p className="puzzle-question">{puzzle.question}</p>
            <form className="answer-form" onSubmit={handleSubmitAnswer}>
              <input
                type="text"
                placeholder="Type your answer..."
                value={answer}
                onChange={(event) => setAnswer(event.target.value)}
                disabled={submitting}
                autoFocus
              />
              <button type="submit" className="btn btn-primary" disabled={submitting}>
                {submitting ? 'Checking...' : 'Submit answer'}
              </button>
            </form>
            {feedback && <div className={`alert ${feedback.type === 'error' ? 'alert-error' : 'alert-success'}`}>{feedback.text}</div>}
            {error && <div className="alert alert-error">{error}</div>}
          </section>

          <section className="panel hints-panel">
            <h2>Hints</h2>
            <p className="muted">Each hint deducts points from the puzzle score. Revealing the same hint again is free.</p>
            <div className="hint-list">
              {puzzle.hints.map((hint) => (
                <div key={hint.id} className="hint-item">
                  <div className="hint-row">
                    <span>
                      Hint {hint.order}
                      <span className="badge badge-penalty">-{hint.penaltyPoints} pts</span>
                    </span>
                    <button
                      type="button"
                      className="btn btn-outline"
                      onClick={() => handleRevealHint(hint.id)}
                      disabled={revealingHintId === hint.id}
                    >
                      {revealingHintId === hint.id ? 'Loading...' : hint.isUsed ? 'Show hint' : 'Reveal hint'}
                    </button>
                  </div>
                  {revealedHints[hint.id] && <p className="hint-text">{revealedHints[hint.id]}</p>}
                </div>
              ))}
            </div>
          </section>
        </>
      ) : (
        <div className="alert alert-error">No active puzzle.</div>
      )}
    </div>
  );
}
