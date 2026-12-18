import type {
  AdminGame,
  AdminStats,
  AdminUser,
  AnswerResult,
  AuthResponse,
  Category,
  GamePayload,
  GameSummary,
  Hint,
  HintPayload,
  LeaderboardEntry,
  LoginPayload,
  Puzzle,
  PuzzlePayload,
  RegisterPayload,
  RevealedHint,
  Report,
  ReportPayload,
  ReportStatus,
  Session,
  Team,
  TeamPayload,
  User,
} from '../types';

const API_BASE = '/api';
const TOKEN_KEY = 'escaperoom.token';

export class ApiError extends Error {
  status: number;
  errors: string[];

  constructor(message: string, status: number, errors: string[]) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.errors = errors;
  }
}

export function getStoredToken(): string | null {
  return localStorage.getItem(TOKEN_KEY);
}

export function setStoredToken(token: string | null): void {
  if (token) {
    localStorage.setItem(TOKEN_KEY, token);
  } else {
    localStorage.removeItem(TOKEN_KEY);
  }
}

function extractErrors(payload: unknown): string[] {
  if (!payload || typeof payload !== 'object') {
    return ['Request failed.'];
  }

  const body = payload as Record<string, unknown>;

  if (Array.isArray(body.errors)) {
    return body.errors.map(String);
  }

  if (body.errors && typeof body.errors === 'object') {
    return Object.values(body.errors as Record<string, unknown>)
      .flat()
      .map(String);
  }

  if (typeof body.title === 'string') {
    return [body.title];
  }

  if (typeof body.message === 'string') {
    return [body.message];
  }

  return ['Request failed.'];
}

interface RequestOptions {
  method?: string;
  body?: unknown;
  auth?: boolean;
}

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const headers: Record<string, string> = {};

  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }

  const token = getStoredToken();
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  let response: Response;
  try {
    response = await fetch(`${API_BASE}${path}`, {
      method: options.method ?? 'GET',
      headers,
      body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
    });
  } catch {
    throw new ApiError('Cannot reach the server. Is the API running?', 0, [
      'Cannot reach the server. Is the API running?',
    ]);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  const text = await response.text();
  let data: unknown = null;

  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      // Server returned non-JSON (e.g. an HTML error page or plain text)
      if (!response.ok) {
        throw new ApiError(
          `Server error (${response.status}).`,
          response.status,
          [`Server error (${response.status}).`],
        );
      }
      throw new ApiError('Unexpected response from server.', response.status, [
        'Unexpected response from server.',
      ]);
    }
  }

  if (!response.ok) {
    const errors = extractErrors(data);
    throw new ApiError(errors.join(' '), response.status, errors);
  }

  return data as T;
}

export const api = {
  // Auth
  register: (payload: RegisterPayload) =>
    request<AuthResponse>('/auth/register', { method: 'POST', body: payload }),
  login: (payload: LoginPayload) =>
    request<AuthResponse>('/auth/login', { method: 'POST', body: payload }),
  me: () => request<User>('/auth/me'),

  // Catalog
  getCategories: () => request<Category[]>('/categories'),
  getGames: (params: { search?: string; categoryId?: string; difficulty?: string } = {}) => {
    const query = new URLSearchParams();
    if (params.search) query.set('search', params.search);
    if (params.categoryId) query.set('categoryId', params.categoryId);
    if (params.difficulty) query.set('difficulty', params.difficulty);
    const qs = query.toString();
    return request<GameSummary[]>(`/games${qs ? `?${qs}` : ''}`);
  },
  getGame: (id: string) => request<GameSummary>(`/games/${id}`),
  getMyGames: () => request<GameSummary[]>('/games/mine'),
  createGame: (payload: GamePayload) =>
    request<GameSummary>('/games', { method: 'POST', body: payload }),
  updateGame: (id: string, payload: GamePayload) =>
    request<GameSummary>(`/games/${id}`, { method: 'PUT', body: payload }),
  deleteGame: (id: string) =>
    request<void>(`/games/${id}`, { method: 'DELETE' }),

  // Sessions / gameplay
  startSession: (payload: { gameId: string; teamId?: string }) =>
    request<Session>('/sessions', { method: 'POST', body: payload }),
  getSession: (id: string) => request<Session>(`/sessions/${id}`),
  revealHint: (sessionId: string, hintId: string) =>
    request<RevealedHint>(`/sessions/${sessionId}/hints/${hintId}`, { method: 'POST' }),
  submitAnswer: (sessionId: string, answer: string) =>
    request<AnswerResult>(`/sessions/${sessionId}/answers`, {
      method: 'POST',
      body: { answer },
    }),

  // Puzzles & hints (authoring)
  getPuzzles: (gameId: string) => request<Puzzle[]>(`/puzzles/game/${gameId}`),
  createPuzzle: (payload: PuzzlePayload) =>
    request<Puzzle>('/puzzles', { method: 'POST', body: payload }),
  updatePuzzle: (id: string, payload: PuzzlePayload) =>
    request<Puzzle>(`/puzzles/${id}`, { method: 'PUT', body: payload }),
  deletePuzzle: (id: string) =>
    request<void>(`/puzzles/${id}`, { method: 'DELETE' }),
  getHints: (puzzleId: string) => request<Hint[]>(`/hints/puzzle/${puzzleId}`),
  createHint: (payload: HintPayload) =>
    request<Hint>('/hints', { method: 'POST', body: payload }),
  updateHint: (id: string, payload: HintPayload) =>
    request<Hint>(`/hints/${id}`, { method: 'PUT', body: payload }),
  deleteHint: (id: string) =>
    request<void>(`/hints/${id}`, { method: 'DELETE' }),

  // Teams
  getMyTeams: () => request<Team[]>('/teams/mine'),
  createTeam: (payload: TeamPayload) =>
    request<Team>('/teams', { method: 'POST', body: payload }),
  joinTeam: (payload: { joinCode: string }) =>
    request<boolean>('/teams/join', { method: 'POST', body: payload }),
  leaveTeam: (id: string) =>
    request<void>(`/teams/${id}`, { method: 'DELETE' }),

  // Leaderboard
  getGlobalLeaderboard: () => request<LeaderboardEntry[]>('/leaderboard/global'),
  getGameLeaderboard: (gameId: string) =>
    request<LeaderboardEntry[]>(`/leaderboard/game/${gameId}`),

  // Reports
  getMyReports: () => request<Report[]>('/reports/mine'),
  createReport: (payload: ReportPayload) =>
    request<Report>('/reports', { method: 'POST', body: payload }),
  getAllReports: () => request<Report[]>('/reports/all'),
  updateReportStatus: (id: string, status: ReportStatus) =>
    request<Report>(`/reports/${id}/status`, { method: 'PUT', body: { status } }),

  // Admin
  getAdminStats: () => request<AdminStats>('/admin/stats'),
  getAdminGames: () => request<AdminGame[]>('/admin/games'),
  moderateGame: (id: string, status: string) =>
    request<unknown>(`/admin/games/${id}/moderate`, { method: 'POST', body: { status } }),
  getAdminUsers: () => request<AdminUser[]>('/admin/users'),
  updateUserRole: (id: string, role: string) =>
    request<unknown>(`/admin/users/${id}/role`, { method: 'POST', body: { role } }),
};
