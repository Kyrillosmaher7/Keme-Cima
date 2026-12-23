import { ListPage } from '@/features/profile/components/ListPage';
import { useListActions } from '../hooks/useWatchlist';

export default function WatchlistPage() {
  const { watchlist, removeWatchlist, clearWatchlist } = useListActions();
  return <ListPage titleKey="watchlist.title" emptyKey="watchlist.empty" items={watchlist.data} isLoading={watchlist.isLoading} error={watchlist.error} onRetry={() => void watchlist.refetch()}
    onRemove={(id) => removeWatchlist.mutate(id)} onClear={() => clearWatchlist.mutate()} removeTitleKey="watchlist.removeTitle" removeMessageKey="watchlist.removeMessage" dateKey="date" />;
}
