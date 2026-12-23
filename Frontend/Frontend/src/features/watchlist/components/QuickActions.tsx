import { Bookmark, BookmarkCheck } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useAuth } from '@/core/hooks/useAuth';
import { ROUTES } from '@/core/constants/routes';
import { useListActions } from '../hooks/useWatchlist';

/** Hover quick action on production cards: add to watchlist. */
export function QuickActions({ contentId }: { contentId: string }) {
  const { t } = useTranslation();
  const nav = useNavigate();
  const { isAuthenticated } = useAuth();
  const { inWatchlist, addWatchlist } = useListActions();
  const saved = isAuthenticated && inWatchlist(contentId);
  const label = saved ? t('actions.inWatchlist') : t('actions.addWatchlist');
  return (
    <button
      aria-label={label} title={label} disabled={saved || addWatchlist.isPending}
      onClick={() => (isAuthenticated ? addWatchlist.mutate(contentId) : nav(ROUTES.LOGIN))}
      className="absolute end-2 top-2 flex h-8 w-8 items-center justify-center rounded-full border border-gold/60 bg-bg/85 text-gold opacity-0 backdrop-blur transition-opacity focus-visible:opacity-100 group-hover:opacity-100 disabled:opacity-100 [@media(hover:none)]:opacity-100"
    >
      {saved ? <BookmarkCheck className="h-4 w-4" /> : <Bookmark className="h-4 w-4" />}
    </button>
  );
}
