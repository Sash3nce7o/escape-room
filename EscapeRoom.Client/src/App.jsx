import { Navigate, Route, Routes } from 'react-router-dom';
import Navbar from './components/Navbar';
import { useAuth } from './context/AuthContext';
import CatalogPage from './pages/CatalogPage';
import GameDetailsPage from './pages/GameDetailsPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import PlayPage from './pages/PlayPage';
import CreateGamePage from './pages/CreateGamePage';
import EditGamePage from './pages/EditGamePage';
import ManagePuzzlesPage from './pages/ManagePuzzlesPage';
import EditPuzzlePage from './pages/EditPuzzlePage';
import EditHintPage from './pages/EditHintPage';
import TeamsPage from './pages/TeamsPage';
import LeaderboardPage from './pages/LeaderboardPage';
import ReportsPage from './pages/ReportsPage';
import AdminPage from './pages/AdminPage';
import NotFoundPage from './pages/NotFoundPage';

function RequireAuth({ children }) {
  const { user, loading } = useAuth();

  if (loading) {
    return <div className="page-loading">Loading...</div>;
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  return children;
}

function RequireRole({ children, role }) {
  const { user, loading } = useAuth();

  if (loading) {
    return <div className="page-loading">Loading...</div>;
  }

  if (!user || !user.roles?.includes(role)) {
    return <Navigate to="/" replace />;
  }

  return children;
}

export default function App() {
  return (
    <div className="app">
      <Navbar />
      <main className="content">
        <Routes>
          <Route path="/" element={<CatalogPage />} />
          <Route path="/games/:id" element={<GameDetailsPage />} />
          <Route path="/play/:sessionId" element={<RequireAuth><PlayPage /></RequireAuth>} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/games/create" element={<RequireRole role="Author"><CreateGamePage /></RequireRole>} />
          <Route path="/games/mine" element={<RequireRole role="Author"><EditGamePage /></RequireRole>} />
          <Route path="/games/:id/edit" element={<RequireRole role="Author"><EditGamePage /></RequireRole>} />
          <Route path="/games/:gameId/puzzles" element={<RequireRole role="Author"><ManagePuzzlesPage /></RequireRole>} />
          <Route path="/games/:gameId/puzzles/:puzzleId/edit" element={<RequireRole role="Author"><EditPuzzlePage /></RequireRole>} />
          <Route path="/games/:gameId/puzzles/:puzzleId/hints/:hintId/edit" element={<RequireRole role="Author"><EditHintPage /></RequireRole>} />
          <Route path="/teams" element={<RequireAuth><TeamsPage /></RequireAuth>} />
          <Route path="/leaderboard" element={<LeaderboardPage />} />
          <Route path="/leaderboard/game/:gameId" element={<LeaderboardPage />} />
          <Route path="/reports" element={<RequireAuth><ReportsPage /></RequireAuth>} />
          <Route path="/admin" element={<RequireRole role="Admin"><AdminPage /></RequireRole>} />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>
    </div>
  );
}
