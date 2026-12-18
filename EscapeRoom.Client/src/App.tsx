import type { ReactNode } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import Navbar from './components/Navbar';
import { useAuth } from './context/AuthContext';
import CatalogPage from './pages/CatalogPage';
import GameDetailsPage from './pages/GameDetailsPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import PlayPage from './pages/PlayPage';
import GameFormPage from './pages/GameFormPage';
import MyGamesPage from './pages/MyGamesPage';
import ManagePuzzlesPage from './pages/ManagePuzzlesPage';
import PuzzleFormPage from './pages/PuzzleFormPage';
import HintFormPage from './pages/HintFormPage';
import TeamsPage from './pages/TeamsPage';
import LeaderboardPage from './pages/LeaderboardPage';
import ReportsPage from './pages/ReportsPage';
import AdminPage from './pages/AdminPage';
import NotFoundPage from './pages/NotFoundPage';
import { PageLoader } from './components/ui';

function RequireAuth({ children }: { children: ReactNode }) {
  const { user, loading } = useAuth();

  if (loading) {
    return <PageLoader label="Checking your session…" />;
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  return <>{children}</>;
}

function RequireRole({ children, role }: { children: ReactNode; role: 'Author' | 'Admin' }) {
  const { user, loading, hasRole } = useAuth();

  if (loading) {
    return <PageLoader label="Checking permissions…" />;
  }

  if (!user || !hasRole(role, 'Admin')) {
    return <Navigate to="/" replace />;
  }

  return <>{children}</>;
}

export default function App() {
  return (
    <div className="min-h-screen">
      <Navbar />
      <main className="min-h-[calc(100vh-4rem)]">
        <Routes>
          <Route path="/" element={<CatalogPage />} />
          <Route path="/games/:id" element={<GameDetailsPage />} />
          <Route
            path="/play/:sessionId"
            element={
              <RequireAuth>
                <PlayPage />
              </RequireAuth>
            }
          />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route
            path="/games/new"
            element={
              <RequireRole role="Author">
                <GameFormPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/mine"
            element={
              <RequireRole role="Author">
                <MyGamesPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:id/edit"
            element={
              <RequireRole role="Author">
                <GameFormPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:gameId/puzzles"
            element={
              <RequireRole role="Author">
                <ManagePuzzlesPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:gameId/puzzles/new"
            element={
              <RequireRole role="Author">
                <PuzzleFormPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:gameId/puzzles/:puzzleId/edit"
            element={
              <RequireRole role="Author">
                <PuzzleFormPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:gameId/puzzles/:puzzleId/hints/new"
            element={
              <RequireRole role="Author">
                <HintFormPage />
              </RequireRole>
            }
          />
          <Route
            path="/games/:gameId/puzzles/:puzzleId/hints/:hintId/edit"
            element={
              <RequireRole role="Author">
                <HintFormPage />
              </RequireRole>
            }
          />
          <Route path="/teams" element={<RequireAuth><TeamsPage /></RequireAuth>} />
          <Route path="/leaderboard" element={<LeaderboardPage />} />
          <Route path="/leaderboard/game/:gameId" element={<LeaderboardPage />} />
          <Route path="/reports" element={<RequireAuth><ReportsPage /></RequireAuth>} />
          <Route
            path="/admin"
            element={
              <RequireRole role="Admin">
                <AdminPage />
              </RequireRole>
            }
          />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>

      <footer className="border-t border-white/5 px-4 py-8 text-center text-xs text-zinc-600">
        EscapeRoom · Read the story. Trust the clues. Beat the clock.
      </footer>
    </div>
  );
}
