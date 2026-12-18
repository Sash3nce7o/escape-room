import { Link } from 'react-router-dom';
import { LockIcon } from '../components/Icons';

export default function NotFoundPage() {
  return (
    <div className="mx-auto flex min-h-[60vh] max-w-md flex-col items-center justify-center px-4 text-center">
      <div className="mb-5 flex h-16 w-16 items-center justify-center rounded-2xl bg-white/5 text-zinc-400">
        <LockIcon className="h-8 w-8" />
      </div>
      <p className="text-6xl font-extrabold tracking-tight text-zinc-800">404</p>
      <h1 className="mt-2 text-xl font-bold text-white">This room does not exist</h1>
      <p className="mt-2 text-sm text-zinc-400">
        The page you were looking for has been moved, hidden, or never existed.
      </p>
      <Link to="/" className="btn-primary mt-6">Back to catalog</Link>
    </div>
  );
}
