import type { AnswerCheckType, Difficulty, GameStatus, ReportStatus } from '../types';

export function formatSeconds(totalSeconds: number): string {
  const safe = Math.max(0, Math.floor(totalSeconds));
  const hours = Math.floor(safe / 3600);
  const minutes = Math.floor((safe % 3600) / 60);
  const seconds = safe % 60;

  if (hours > 0) {
    return `${hours}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
  }
  return `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
}

export function formatDate(value: string | null | undefined): string {
  if (!value) return '—';
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '—';
  return date.toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  });
}

export function difficultyBadgeClass(difficulty: Difficulty | string): string {
  switch (difficulty) {
    case 'Easy':
      return 'badge-emerald';
    case 'Medium':
      return 'badge-amber';
    case 'Hard':
      return 'badge-rose';
    default:
      return 'badge-zinc';
  }
}

export function statusBadgeClass(status: GameStatus | string): string {
  switch (status) {
    case 'Published':
      return 'badge-emerald';
    case 'Draft':
      return 'badge-zinc';
    case 'PendingReview':
      return 'badge-amber';
    case 'Unpublished':
      return 'badge-sky';
    case 'Rejected':
      return 'badge-rose';
    default:
      return 'badge-zinc';
  }
}

export function reportStatusBadgeClass(status: ReportStatus | string): string {
  switch (status) {
    case 'Open':
      return 'badge-amber';
    case 'Resolved':
      return 'badge-emerald';
    case 'Dismissed':
      return 'badge-zinc';
    default:
      return 'badge-zinc';
  }
}

export function checkTypeLabel(checkType: AnswerCheckType | string): string {
  switch (checkType) {
    case 'ExactMatch':
      return 'Exact match';
    case 'CaseInsensitive':
      return 'Case insensitive';
    case 'Numeric':
      return 'Numeric';
    case 'NormalizedText':
      return 'Normalized text';
    default:
      return checkType;
  }
}
