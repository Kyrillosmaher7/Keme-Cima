import { useMemo, useState } from 'react';
import { Search, Trash2, X } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { CONTENT_TYPES } from '@/core/constants';
import { contentKind, formatDate } from '@/core/utilities/format';
import { confirmAction } from '@/shared/feedback/confirmStore';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { CardSkeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { entryIdOf, type ListItem } from '@/features/watchlist/api/watchlistApi';

interface Props {
  titleKey: string; emptyKey: string; items?: ListItem[]; isLoading: boolean; error: unknown; onRetry: () => void;
  onRemove: (entryId: string) => void; onClear?: () => void; clearTitleKey?: string; clearMessageKey?: string; removeTitleKey: string; removeMessageKey: string; dateKey: 'date' | 'watchedDate';
}

/** Shared list view for Watchlist and Watch history: search, type filter, sort by date added/watched, remove. */
export function ListPage(p: Props) {
  const { t, i18n } = useTranslation();
  const [q, setQ] = useState('');
  const [type, setType] = useState('');
  const [order, setOrder] = useState<'desc' | 'asc'>('desc');
  const shown = useMemo(() => {
    const date = (i: ListItem) => +new Date(i[p.dateKey] ?? i.uploadingDate);
    return (p.items ?? [])
      .filter((i) => i.title.toLowerCase().includes(q.trim().toLowerCase()))
      .filter((i) => !type || contentKind(i) === type)
      .sort((a, b) => (order === 'desc' ? date(b) - date(a) : date(a) - date(b)));
  }, [p.items, p.dateKey, q, type, order]);
  return (
    <div className="container-page py-8">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-3xl font-extrabold">{t(p.titleKey)}</h1>
        {p.onClear && !!p.items?.length && (
          <button className="btn-ghost" onClick={async () => { if (await confirmAction({ titleKey: p.clearTitleKey ?? 'watchlist.clearTitle', messageKey: p.clearMessageKey ?? 'watchlist.clearMessage', confirmKey: 'lists.clear', destructive: true })) p.onClear?.(); }}><Trash2 className="h-4 w-4" />{t('lists.clear')}</button>
        )}
      </div>
      <div className="mt-5 flex flex-wrap gap-3">
        <div className="relative w-full sm:w-72"><Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted" /><input className="field ps-9" value={q} onChange={(e) => setQ(e.target.value)} placeholder={t('lists.search')} aria-label={t('lists.search')} /></div>
        <select className="field !w-auto" value={type} onChange={(e) => setType(e.target.value)} aria-label={t('explore.type')}>
          <option value="">{t('explore.allTypes')}</option>
          {Object.values(CONTENT_TYPES).map((c) => <option key={c} value={c.toLowerCase()}>{t(`kind.${c.toLowerCase()}`)}</option>)}
        </select>
        <select className="field !w-auto" value={order} onChange={(e) => setOrder(e.target.value as 'asc' | 'desc')} aria-label={t('explore.sort')}>
          <option value="desc">{t('lists.newestFirst')}</option><option value="asc">{t('lists.oldestFirst')}</option>
        </select>
      </div>
      <div className="mt-6">
        {p.isLoading ? <div className="grid grid-cols-2 gap-4 sm:grid-cols-4 lg:grid-cols-6">{Array.from({ length: 6 }, (_, i) => <CardSkeleton key={i} />)}</div>
          : p.error ? <ErrorState error={p.error} onRetry={p.onRetry} />
          : !shown.length ? <EmptyState titleKey={p.items?.length ? 'states.noMatches' : p.emptyKey} />
          : <div className="grid grid-cols-2 gap-x-4 gap-y-6 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-6">
            {shown.map((i) => {
              const entry = entryIdOf(i);
              const when = formatDate(i[p.dateKey], i18n.language);
              return (
                <div key={i.id} className="relative">
                  <ProductionCard item={i} />
                  {when && <p className="text-xs text-muted">{when}</p>}
                  <button disabled={!entry} title={!entry ? t('actions.removeUnavailable') : t('common.remove')} aria-label={t('common.remove')}
                    onClick={async () => { if (entry && await confirmAction({ titleKey: p.removeTitleKey, messageKey: p.removeMessageKey, confirmKey: 'common.remove', destructive: true })) p.onRemove(entry); }}
                    className="absolute bottom-0 end-0 rounded-full border border-border bg-surface p-1.5 text-muted hover:border-danger hover:text-danger disabled:cursor-not-allowed disabled:opacity-40"><X className="h-3.5 w-3.5" /></button>
                </div>
              );
            })}
          </div>}
      </div>
    </div>
  );
}
