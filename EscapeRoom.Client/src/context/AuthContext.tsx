import { createContext, useContext, useEffect, useState, type ReactNode } from 'react';
import { api, getStoredToken, setStoredToken } from '../api/client';
import type { User } from '../types';

interface AuthContextValue {
  user: User | null;
  loading: boolean;
  login: (email: string, password: string) => Promise<User>;
  register: (email: string, userName: string, password: string) => Promise<User>;
  logout: () => void;
  hasRole: (...roles: string[]) => boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let cancelled = false;

    if (!getStoredToken()) {
      setLoading(false);
      return undefined;
    }

    api
      .me()
      .then((profile) => {
        if (!cancelled) setUser(profile);
      })
      .catch(() => {
        setStoredToken(null);
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, []);

  async function login(email: string, password: string): Promise<User> {
    const response = await api.login({ email, password });
    setStoredToken(response.token);
    setUser(response.user);
    return response.user;
  }

  async function register(email: string, userName: string, password: string): Promise<User> {
    const response = await api.register({ email, userName, password });
    setStoredToken(response.token);
    setUser(response.user);
    return response.user;
  }

  function logout(): void {
    setStoredToken(null);
    setUser(null);
  }

  function hasRole(...roles: string[]): boolean {
    if (!user) return false;
    return roles.length === 0 || roles.some((role) => user.roles.includes(role));
  }

  return (
    <AuthContext.Provider value={{ user, loading, login, register, logout, hasRole }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return context;
}
