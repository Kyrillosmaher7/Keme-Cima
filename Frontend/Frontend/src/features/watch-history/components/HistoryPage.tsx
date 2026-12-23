import { ListPage } from '@/features/profile/components/ListPage';
import { useListActions } from '@/features/watchlist/hooks/useWatchlist';

export default function HistoryPage() {
  const { history, removeHistory } = useListActions();
  return <ListPage titleKey="history.title" emptyKey="history.empty" items={history.data} isLoading={history.isLoading} error={history.error} onRetry={() => void history.refetch()}
    onRemove={(id) => removeHistory.mutate(id)} removeTitleKey="history.removeTitle" removeMessageKey="history.removeMessage" dateKey="watchedDate" />;
}
