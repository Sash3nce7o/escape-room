import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/');
  }

  const isAuthPage = typeof window !== 'undefined' && 
    (window.location.pathname === '/login' || window.location.pathname === '/register');

  return (
    <header className="navbar">
      <Link to="/" className="brand">
        <span className="brand-mark">ER</span>
        Escape Room
      </Link>
      {!isAuthPage && (
        <>
          <ul className="nav-links">
            <li><NavLink to="/" end>Catalog</NavLink></li>
            <li><NavLink to="/leaderboard">Leaderboard</NavLink></li>
            <li><NavLink to="/teams">Teams</NavLink></li>
            {user && user.roles?.includes('Author') && (
              <li><NavLink to="/games/create">Create Game</NavLink></li>
            )}
            {user && user.roles?.includes('Author') && (
              <li><NavLink to="/games/mine">My Games</NavLink></li>
            )}
            {user && user.roles?.includes('Admin') && (
              <li><NavLink to="/admin">Admin Panel</NavLink></li>
            )}
          </ul>
          <div className="nav-user">
            {user ? (
              <>
                <span className="user-chip">{user.userName || user.email}</span>
                <button type="button" className="btn btn-ghost" onClick={handleLogout}>
                  Log out
                </button>
              </>
            ) : (
              <>
                <NavLink to="/login" className="btn btn-outline">Log in</NavLink>
                <NavLink to="/register" className="btn btn-primary">Register</NavLink>
              </>
            )}
          </div>
        </>
      )}
    </header>
  );
}
