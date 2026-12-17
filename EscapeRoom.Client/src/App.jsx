import { Link, Navigate, Route, Routes } from 'react-router-dom';
import Navbar from './components/Navbar';
import { useAuth } from './context/AuthContext';
import CatalogPage from './pages/CatalogPage';
import LoginPage from './pages/LoginPage';
import PlayPage from './pages/PlayPage';
import RegisterPage from './pages/RegisterPage';

function RequireAuth({ children }) {
  const { user, loading } = useAuth();

  if (loading) {
    return <div className="page"><div className="page-loading">Loading...</div></div>;
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  return children;
}

function NotFoundPage() {
  return (
    <div className="page">
      <div className="empty-state">
        <h2>Page not found</h2>
        <p>The page you are looking for does not exist.</p>
        <Link to="/" className="btn btn-primary">Back to catalog</Link>
      </div>
    </div>
  );
}

export default function App() {
  return (
    <div className="app">
      <Navbar />
      <main className="content">
        <Routes>
          <Route path="/" element={<CatalogPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/play/:sessionId" element={<RequireAuth><PlayPage /></RequireAuth>} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>
    </div>
  );
}
