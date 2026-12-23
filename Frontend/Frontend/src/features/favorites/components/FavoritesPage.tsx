import { ListPage } from '@/features/profile/components/ListPage';
import { useFavoriteActions } from '../hooks/useFavorites';

export default function FavoritesPage() {
  const { favorites, remove, clear } = useFavoriteActions();
  return <ListPage titleKey="favorites.title" emptyKey="favorites.empty" items={favorites.data} isLoading={favorites.isLoading} error={favorites.error} onRetry={() => void favorites.refetch()}
    onRemove={(id) => remove.mutate(id)} onClear={() => clear.mutate()} clearTitleKey="favorites.clearTitle" clearMessageKey="favorites.clearMessage" removeTitleKey="favorites.removeTitle" removeMessageKey="favorites.removeMessage" dateKey="date" />;
}
