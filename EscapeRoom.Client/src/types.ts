export type Difficulty = 'Easy' | 'Medium' | 'Hard';

export type GameStatus =
  | 'Draft'
  | 'PendingReview'
  | 'Published'
  | 'Unpublished'
  | 'Rejected';

export type AnswerCheckType =
  | 'ExactMatch'
  | 'CaseInsensitive'
  | 'Numeric'
  | 'NormalizedText';

export type SessionStatus = 'Active' | 'Finished' | 'Expired';

export type ReportStatus = 'Open' | 'Resolved' | 'Dismissed';

export type ReportTargetType = 'Game' | 'User';

export interface User {
  id: string;
  email: string;
  userName: string;
  roles: string[];
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface RegisterPayload {
  email: string;
  userName: string;
  password: string;
}

export interface Category {
  id: string;
  name: string;
  description?: string | null;
  gameCount: number;
}

export interface GameSummary {
  id: string;
  title: string;
  description: string;
  story?: string | null;
  coverImageUrl?: string | null;
  difficulty: Difficulty;
  status: GameStatus;
  timeLimitMinutes: number;
  categoryId: string;
  categoryName: string;
  authorId: string;
  authorName: string;
  puzzleCount: number;
  createdAt: string;
}

export interface GamePayload {
  title: string;
  description: string;
  story?: string | null;
  coverImageUrl?: string | null;
  difficulty: Difficulty;
  status: GameStatus;
  timeLimitMinutes: number;
  categoryId: string;
}

export interface Hint {
  id: string;
  puzzleId: string;
  text: string;
  penaltyPoints: number;
  order: number;
}

export interface HintPayload {
  puzzleId: string;
  text: string;
  penaltyPoints: number;
  order: number;
}

export interface Puzzle {
  id: string;
  gameId: string;
  title: string;
  question: string;
  checkType: AnswerCheckType;
  points: number;
  order: number;
  hints: Hint[];
}

export interface PuzzlePayload {
  gameId: string;
  title: string;
  question: string;
  answer?: string | null;
  checkType: AnswerCheckType;
  points: number;
  order: number;
}

export interface SessionHint {
  id: string;
  order: number;
  penaltyPoints: number;
  isUsed: boolean;
}

export interface RevealedHint {
  hintId: string;
  puzzleId: string;
  text: string;
  penaltyPoints: number;
  alreadyUsed: boolean;
}

export interface SessionPuzzle {
  id: string;
  title: string;
  question: string;
  points: number;
  order: number;
  hints: SessionHint[];
}

export interface Session {
  id: string;
  gameId: string;
  gameTitle: string;
  gameStory: string;
  status: SessionStatus;
  currentPuzzleOrder: number;
  totalPuzzles: number;
  startedAt: string;
  finishedAt?: string | null;
  expiresAt?: string | null;
  currentPuzzle?: SessionPuzzle | null;
  score?: number | null;
  hintsUsed?: number | null;
  completionTimeSeconds?: number | null;
}

export interface AnswerResult {
  sessionId: string;
  isCorrect: boolean;
  sessionCompleted: boolean;
  status: SessionStatus;
  currentPuzzleOrder: number;
  score?: number | null;
  hintsUsed?: number | null;
  completionTimeSeconds?: number | null;
}

export interface Team {
  id: string;
  name: string;
  joinCode: string;
  createdAt: string;
  memberCount: number;
  isOwner: boolean;
}

export interface TeamPayload {
  name: string;
  joinCode: string;
}

export interface LeaderboardEntry {
  userId: string;
  userName: string;
  email: string;
  totalScore: number;
  gamesCompleted: number;
}

export interface Report {
  id: string;
  reporterId: string;
  reporterEmail: string;
  targetType: ReportTargetType;
  targetId: string;
  reason: string;
  status: ReportStatus;
  createdAt: string;
}

export interface ReportPayload {
  targetType: ReportTargetType;
  targetId: string;
  reason: string;
}

export interface AdminStats {
  totalGames: number;
  publishedGames: number;
  totalUsers: number;
  totalSessions: number;
  completedSessions: number;
  openReports: number;
}

export interface AdminGame {
  id: string;
  title: string;
  description: string;
  story?: string | null;
  status: GameStatus;
  authorId: string;
  authorEmail: string;
  puzzleCount: number;
}

export interface AdminUser {
  id: string;
  email: string;
  userName: string;
  roles: string[];
}
