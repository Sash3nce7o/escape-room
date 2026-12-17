import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/');
  }

  return (
    <header className="navbar">
      <Link to="/" className="brand">
        <span className="brand-mark">ER</span>
        Escape Room
      </Link>
      <nav className="nav-links">
        <NavLink to="/" end>Catalog</NavLink>
      </nav>
      <div className="nav-user">
        {user ? (
          <>
            <span className="user-chip">{user.userName || user.email}</span>
            <button type="button" className="btn btn-ghost" onClick={handleLogout}>Log out</button>
          </>
        ) : (
          <>
            <NavLink to="/login" className="btn btn-ghost">Log in</NavLink>
            <NavLink to="/register" className="btn btn-primary">Register</NavLink>
          </>
        )}
      </div>
    </header>
  );
}
