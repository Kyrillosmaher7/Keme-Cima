import { useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Search } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { NATIONALITY } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { useDebounce } from '@/core/hooks/useDebounce';
import { Pagination } from '@/shared/ui/Pagination';
import { Skeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { useUsers, userFullName } from '../hooks/useUsers';
import { UserStats } from './UserStats';

export default function UsersPage() {
  const { t } = useTranslation();
  const { user: me } = useAuth();
  const [sp, setSp] = useSearchParams();
  const page = Math.max(1, Number(sp.get('page')) || 1);
  const [text, setText] = useState(sp.get('q') ?? '');
  const q = useDebounce(text.trim(), 400);
  const { data, isLoading, error, refetch } = useUsers(sp.get('q') ?? '', page);

  useEffect(() => {
    if (q === (sp.get('q') ?? '')) return;
    const n = new URLSearchParams(sp);
    if (q) n.set('q', q); else n.delete('q');
    n.delete('page');
    setSp(n, { replace: true });
  }, [q]); // eslint-disable-line react-hooks/exhaustive-deps

  return (
    <div className="container-page py-8">
      <h1 className="text-3xl font-extrabold">{t('users.title')}</h1>
      <p className="mt-1 text-muted">{t('users.subtitle')}</p>
      <div className="relative mt-5 md:w-96">
        <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted" />
        <input className="field ps-9" value={text} onChange={(e) => setText(e.target.value)} placeholder={t('users.search')} aria-label={t('users.search')} />
      </div>
      <div className="mt-6">
        {isLoading ? <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">{Array.from({ length: 6 }, (_, i) => <Skeleton key={i} className="h-40" />)}</div>
          : error ? <ErrorState error={error} onRetry={() => void refetch()} />
          : !data?.items.length ? <EmptyState titleKey="users.empty" />
          : (
            <ul className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {data.items.map((u) => {
                const name = userFullName(u);
                const country = NATIONALITY[u.nationality];
                return (
                  <motion.li key={u.id} whileHover={{ y: -4 }}>
                    <Link to={u.id === me?.id ? ROUTES.PROFILE : ROUTES.USER_DETAIL(u.id)} className="block rounded-3xl border border-border bg-surface p-4 transition-colors hover:border-gold">
                      <div className="flex items-center gap-3">
                        <span className="flex h-12 w-12 shrink-0 items-center justify-center rounded-full border border-gold/60 bg-gold/10 text-xl font-extrabold text-gold" aria-hidden>{name[0]?.toUpperCase()}</span>
                        <div className="min-w-0">
                          <p className="truncate font-bold">{name} {u.id === me?.id && <span className="chip chip-active ms-1">{t('users.you')}</span>}</p>
                          <p className="truncate text-sm text-muted">@{u.userName}{country ? ` • ${t(`countries.${country}`, { defaultValue: country.replace(/_/g, ' ') })}` : ''}</p>
                        </div>
                      </div>
                      <div className="mt-4"><UserStats user={u} own={u.id === me?.id} /></div>
                    </Link>
                  </motion.li>
                );
              })}
            </ul>
          )}
      </div>
      <Pagination page={page} totalPages={data?.totalPages ?? 1} onChange={(p) => { const n = new URLSearchParams(sp); n.set('page', String(p)); setSp(n); window.scrollTo({ top: 0 }); }} />
    </div>
  );
}
