import { useEffect, useState } from 'react';
import { Link, NavLink, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import {
  FlagIcon,
  LockIcon,
  LogOutIcon,
  MenuIcon,
  ShieldIcon,
  TrophyIcon,
  UserIcon,
  UsersIcon,
  XIcon,
} from './Icons';

interface NavItem {
  to: string;
  label: string;
  icon: React.ReactNode;
}

export default function Navbar() {
  const { user, logout, hasRole } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [mobileOpen, setMobileOpen] = useState(false);

  useEffect(() => {
    setMobileOpen(false);
  }, [location.pathname]);

  function handleLogout() {
    logout();
    navigate('/');
  }

  const links: NavItem[] = [
    { to: '/', label: 'Catalog', icon: <LockIcon className="h-4 w-4" /> },
    { to: '/leaderboard', label: 'Leaderboard', icon: <TrophyIcon className="h-4 w-4" /> },
  ];

  if (user) {
    links.push({ to: '/teams', label: 'Teams', icon: <UsersIcon className="h-4 w-4" /> });
    links.push({ to: '/reports', label: 'Reports', icon: <FlagIcon className="h-4 w-4" /> });
  }

  if (hasRole('Author', 'Admin')) {
    links.push({ to: '/games/mine', label: 'My Games', icon: <LockIcon className="h-4 w-4" /> });
  }

  if (hasRole('Admin')) {
    links.push({ to: '/admin', label: 'Admin', icon: <ShieldIcon className="h-4 w-4" /> });
  }

  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `inline-flex items-center gap-1.5 rounded-lg px-3 py-1.5 text-sm font-medium transition-colors ${
      isActive
        ? 'bg-white/10 text-white'
        : 'text-zinc-400 hover:bg-white/5 hover:text-zinc-100'
    }`;

  return (
    <header className="sticky top-0 z-50 border-b border-white/10 bg-zinc-950/80 backdrop-blur-xl">
      <div className="mx-auto flex h-16 max-w-6xl items-center justify-between gap-4 px-4 sm:px-6 lg:px-8">
        <Link to="/" className="group flex items-center gap-2.5">
          <span className="flex h-9 w-9 items-center justify-center rounded-xl bg-gradient-to-br from-emerald-400 to-teal-500 text-emerald-950 shadow-lg shadow-emerald-500/20 transition-transform group-hover:scale-105">
            <LockIcon className="h-5 w-5" />
          </span>
          <span className="text-lg font-bold tracking-tight text-white">
            Escape<span className="text-emerald-400">Room</span>
          </span>
        </Link>

        <nav className="hidden items-center gap-1 md:flex">
          {links.map((item) => (
            <NavLink key={item.to} to={item.to} end={item.to === '/'} className={linkClass}>
              {item.label}
            </NavLink>
          ))}
        </nav>

        <div className="hidden items-center gap-3 md:flex">
          {user ? (
            <>
              <div className="flex items-center gap-2 rounded-xl border border-white/10 bg-white/5 px-3 py-1.5">
                <UserIcon className="h-4 w-4 text-zinc-400" />
                <span className="max-w-[10rem] truncate text-sm font-medium text-zinc-200">
                  {user.userName}
                </span>
                {user.roles.length > 0 && (
                  <span className="badge-violet">{user.roles[0]}</span>
                )}
              </div>
              <button type="button" onClick={handleLogout} className="btn-ghost btn-sm">
                <LogOutIcon className="h-4 w-4" />
                Logout
              </button>
            </>
          ) : (
            <>
              <Link to="/login" className="btn-ghost btn-sm">
                Sign in
              </Link>
              <Link to="/register" className="btn-primary btn-sm">
                Get started
              </Link>
            </>
          )}
        </div>

        <button
          type="button"
          className="btn-ghost btn-sm md:hidden"
          onClick={() => setMobileOpen((open) => !open)}
          aria-label="Toggle menu"
          aria-expanded={mobileOpen}
        >
          {mobileOpen ? <XIcon className="h-5 w-5" /> : <MenuIcon className="h-5 w-5" />}
        </button>
      </div>

      {mobileOpen && (
        <div className="border-t border-white/10 bg-zinc-950/95 px-4 py-4 md:hidden">
          <nav className="flex flex-col gap-1">
            {links.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === '/'}
                className={({ isActive }) =>
                  `flex items-center gap-2.5 rounded-lg px-3 py-2.5 text-sm font-medium ${
                    isActive ? 'bg-white/10 text-white' : 'text-zinc-300'
                  }`
                }
              >
                {item.icon}
                {item.label}
              </NavLink>
            ))}
          </nav>

          <div className="mt-4 border-t border-white/10 pt-4">
            {user ? (
              <div className="space-y-3">
                <div className="flex items-center gap-2 text-sm text-zinc-300">
                  <UserIcon className="h-4 w-4" />
                  {user.userName}
                </div>
                <button type="button" onClick={handleLogout} className="btn-secondary w-full">
                  <LogOutIcon className="h-4 w-4" />
                  Logout
                </button>
              </div>
            ) : (
              <div className="flex gap-2">
                <Link to="/login" className="btn-secondary flex-1">
                  Sign in
                </Link>
                <Link to="/register" className="btn-primary flex-1">
                  Get started
                </Link>
              </div>
            )}
          </div>
        </div>
      )}
    </header>
  );
}
