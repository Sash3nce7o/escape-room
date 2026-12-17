const API_BASE = '/api';
const TOKEN_KEY = 'escaperoom.token';

export function getStoredToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function setStoredToken(token) {
  if (token) {
    localStorage.setItem(TOKEN_KEY, token);
  } else {
    localStorage.removeItem(TOKEN_KEY);
  }
}

function extractErrors(payload) {
  if (!payload) {
    return ['Request failed.'];
  }

  if (Array.isArray(payload.errors)) {
    return payload.errors;
  }

  if (payload.errors && typeof payload.errors === 'object') {
    return Object.values(payload.errors).flat();
  }

  if (typeof payload.title === 'string') {
    return [payload.title];
  }

  return ['Request failed.'];
}

async function request(path, options = {}) {
  const headers = { ...(options.headers || {}) };

  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }

  const token = getStoredToken();

  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE}${path}`, {
    method: options.method || 'GET',
    headers,
    body: options.body !== undefined ? JSON.stringify(options.body) : undefined
  });

  if (response.status === 204) {
    return null;
  }

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const errors = extractErrors(data);
    const error = new Error(errors.join(' '));
    error.errors = errors;
    error.status = response.status;
    throw error;
  }

  return data;
}

export const api = {
  register: (payload) => request('/auth/register', { method: 'POST', body: payload }),
  login: (payload) => request('/auth/login', { method: 'POST', body: payload }),
  me: () => request('/auth/me'),
  getCategories: () => request('/categories'),
  getGames: (params = {}) => {
    const search = new URLSearchParams();

    if (params.search) {
      search.set('search', params.search);
    }

    if (params.categoryId) {
      search.set('categoryId', params.categoryId);
    }

    const query = search.toString();
    return request(`/games${query ? `?${query}` : ''}`);
  },
  startSession: (gameId, teamId = null) =>
    request('/sessions', { method: 'POST', body: { gameId, teamId } }),
  getSession: (id) => request(`/sessions/${id}`),
  revealHint: (sessionId, hintId) =>
    request(`/sessions/${sessionId}/hints/${hintId}`, { method: 'POST' }),
  submitAnswer: (sessionId, answer) =>
    request(`/sessions/${sessionId}/answers`, { method: 'POST', body: { answer } })
};
