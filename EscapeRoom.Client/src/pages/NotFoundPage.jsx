import { Link } from 'react-router-dom';

export default function NotFoundPage() {
  return (
    <div className="page error-page">
      <div className="error-code">404</div>
      <h1>Room not found</h1>
      <p style={{ color: '#9a9aa6', marginBottom: 24 }}>
        The escape room you're looking for doesn't exist or has been removed.
      </p>
      <Link to="/" className="btn btn-primary">Back to catalog</Link>
    </div>
  );
}
