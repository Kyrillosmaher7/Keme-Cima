import { useState } from 'react';
import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { Star } from 'lucide-react';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { formatDate } from '@/core/utilities/format';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { Skeleton } from '@/shared/ui/Skeleton';
import { useHistory, useWatchlist } from '@/features/watchlist/hooks/useWatchlist';
import { useFavorites } from '@/features/favorites/hooks/useFavorites';
import { useMyRates } from '@/features/reviews/hooks/useReviews';
import { profileApi } from '../api/profileApi';

const TABS = ['overview', 'history', 'watchlist', 'favorites', 'reviews', 'ratings'] as const;
type Tab = (typeof TABS)[number];

export default function ProfilePage() {
  const { t, i18n } = useTranslation();
  const { user } = useAuth();
  const [tab, setTab] = useState<Tab>('overview');
  const info = useQuery({ queryKey: QUERY_KEYS.USER.DETAIL(user?.id ?? ''), queryFn: () => profileApi.byId(user?.id ?? ''), enabled: !!user?.id, retry: false });
  const history = useHistory();
  const watchlist = useWatchlist();
  const rates = useMyRates();
  const favorites = useFavorites();
  const name = info.data ? `${info.data.firstName} ${info.data.lastName}`.trim() : user?.userName ?? '';
  const mine = rates.data ?? [];
  const avg = mine.length ? mine.reduce((s, r) => s + r.value, 0) / mine.length : 0;
  const stats = [
    { k: 'watched', v: history.data?.length ?? 0 }, { k: 'reviews', v: mine.filter((r) => r.review).length },
    { k: 'avg', v: avg ? avg.toFixed(1) : '–' }, { k: 'watchlist', v: watchlist.data?.length ?? 0 }, { k: 'favorites', v: favorites.data?.length ?? 0 },
  ];
  return (
    <div className="container-page py-8">
      <header className="motif flex flex-col items-center gap-5 rounded-[2rem] border border-gold/40 bg-surface p-6 text-center sm:flex-row sm:text-start">
        <span className="flex h-24 w-24 items-center justify-center rounded-full border-2 border-gold bg-gold/10 text-4xl font-extrabold text-gold" aria-hidden>{(name || '?')[0]?.toUpperCase()}</span>
        <div className="flex-1">
          <h1 className="text-3xl font-extrabold">{name}</h1>
          {info.data?.userName && <p className="text-muted">@{info.data.userName}</p>}
          {info.isLoading && <Skeleton className="mt-2 h-4 w-40" />}
          {info.data && <p className="mt-1 text-sm text-muted">{[info.data.email, info.data.phoneNumber, info.data.age ? t('profile.age', { count: info.data.age }) : null].filter(Boolean).join(' • ')}</p>}
        </div>
        <div className="flex flex-wrap justify-center gap-2"><Link to={`${ROUTES.SETTINGS}#privacy`} className="btn-gold">{t('settings.privacy')}</Link><Link to={ROUTES.SETTINGS} className="btn-ghost">{t('nav.settings')}</Link></div>
      </header>
      <dl className="mt-6 grid grid-cols-2 gap-3 sm:grid-cols-5">
        {stats.map((s) => <div key={s.k} className="rounded-2xl border border-border bg-surface p-4 text-center"><dd className="text-2xl font-extrabold text-gold">{s.v}</dd><dt className="text-xs text-muted">{t(`profile.stats.${s.k}`)}</dt></div>)}
      </dl>
      <div className="no-scrollbar mt-8 flex gap-2 overflow-x-auto" role="tablist">
        {TABS.map((x) => <button key={x} role="tab" aria-selected={tab === x} onClick={() => setTab(x)} className={`chip ${tab === x ? 'chip-active' : ''}`}>{t(`profile.tabs.${x}`)}</button>)}
      </div>
      <div className="mt-6" role="tabpanel">
        {tab === 'overview' && (
          <div className="space-y-8">
            <Mini title={t('profile.tabs.history')} q={history} to={ROUTES.HISTORY} />
            <Mini title={t('profile.tabs.watchlist')} q={watchlist} to={ROUTES.WATCHLIST} />
          </div>
        )}
        {tab === 'history' && <Grid q={history} />}
        {tab === 'watchlist' && <Grid q={watchlist} />}
        {tab === 'favorites' && <Grid q={favorites} />}
        {(tab === 'reviews' || tab === 'ratings') && (
          rates.isError ? <ErrorState error={rates.error} onRetry={() => void rates.refetch()} />
          : !mine.length ? <EmptyState titleKey="profile.noRatings" />
          : <ul className="space-y-3">{mine.filter((r) => tab === 'ratings' || r.review).map((r) => (
            <li key={r.id} className="rounded-2xl border border-border bg-surface p-4">
              <div className="flex items-center justify-between"><Link className="font-bold hover:text-gold" to={ROUTES.PRODUCTION_DETAIL(r.digitalContentId)}>{t('profile.viewProduction')}</Link><span className="flex items-center gap-1 font-bold text-gold"><Star className="h-4 w-4 fill-gold" />{r.value}</span></div>
              {tab === 'reviews' && <p className="mt-2 whitespace-pre-wrap text-sm">{r.review}</p>}
              <p className="mt-1 text-xs text-muted">{formatDate(r.date, i18n.language)}</p>
            </li>))}</ul>
        )}
      </div>
    </div>
  );
}

type ListQ = ReturnType<typeof useHistory>;
function Grid({ q }: { q: ListQ }) {
  if (q.isError) return <ErrorState error={q.error} onRetry={() => void q.refetch()} />;
  if (!q.data?.length) return <EmptyState titleKey="states.empty" />;
  return <div className="grid grid-cols-2 gap-x-4 gap-y-6 sm:grid-cols-4 lg:grid-cols-6">{q.data.map((i) => <ProductionCard key={i.id} item={i} />)}</div>;
}
function Mini({ title, q, to }: { title: string; q: ListQ; to: string }) {
  const { t } = useTranslation();
  return (
    <section>
      <div className="mb-3 flex items-center justify-between"><h2 className="text-xl font-bold">{title}</h2><Link to={to} className="text-sm font-semibold text-gold hover:underline">{t('common.viewAll')}</Link></div>
      {q.data?.length ? <div className="grid grid-cols-3 gap-4 sm:grid-cols-6">{q.data.slice(0, 6).map((i) => <ProductionCard key={i.id} item={i} />)}</div> : <EmptyState titleKey="states.empty" />}
    </section>
  );
}
