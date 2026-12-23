import { useState } from 'react';
import { Link, Navigate, useParams } from 'react-router-dom';
import { Lock, Star } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { NATIONALITY } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { formatDate } from '@/core/utilities/format';
import type { DigitalContent, Rate } from '@/core/types/api';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { Skeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { useUser, useUserList, userFullName } from '../hooks/useUsers';
import { isListPublic, LIST_KINDS, type ListKind } from '../privacy';
import { UserStats } from './UserStats';

/** Another member's page. Each list is shown only if its owner made it public; email and phone are never shown. */
export default function UserDetailPage() {
  const { t, i18n } = useTranslation();
  const { id = '' } = useParams();
  const { user: me, isAuthenticated } = useAuth();
  const user = useUser(id);
  const u = user.data;
  const firstPublic = u ? LIST_KINDS.find((k) => isListPublic(u, k)) : undefined;
  const [picked, setPicked] = useState<ListKind | null>(null);
  const tab: ListKind = picked ?? firstPublic ?? 'favorites';
  const visible = !!u && isListPublic(u, tab);
  const list = useUserList(tab, id, visible && isAuthenticated);

  if (id && id === me?.id) return <Navigate to={ROUTES.PROFILE} replace />;
  if (user.isLoading) return <div className="container-page py-10"><Skeleton className="h-60 w-full" /></div>;
  if (user.isError) return <div className="container-page py-10"><ErrorState error={user.error} onRetry={() => void user.refetch()} /></div>;
  if (!u) return <div className="container-page py-10"><EmptyState titleKey="users.notFound" /></div>;
  const name = userFullName(u);
  const country = NATIONALITY[u.nationality];

  const panel = () => {
    if (!visible) return <div className="flex flex-col items-center gap-2 rounded-3xl border border-dashed border-border p-10 text-center"><Lock className="h-8 w-8 text-gold/70" /><p className="font-semibold">{t('users.privateTitle')}</p><p className="text-sm text-muted">{t(`users.privateText.${tab}`, { name })}</p></div>;
    if (!isAuthenticated) return <div className="rounded-3xl border border-dashed border-border p-8 text-center"><p className="text-sm text-muted">{t('users.loginToView')}</p><Link to={ROUTES.LOGIN} state={{ from: ROUTES.USER_DETAIL(id) }} className="btn-gold mt-3">{t('auth.login')}</Link></div>;
    if (list.isLoading) return <Skeleton className="h-40 w-full" />;
    if (list.isError) return <ErrorState error={list.error} onRetry={() => void list.refetch()} />;
    if (!list.data?.length) return <EmptyState titleKey="states.empty" />;
    if (tab === 'ratings') {
      return (
        <ul className="space-y-3">
          {(list.data as unknown as Rate[]).map((r) => (
            <li key={r.id} className="rounded-2xl border border-border bg-surface p-4">
              <div className="flex items-center justify-between"><Link className="font-bold hover:text-gold" to={ROUTES.PRODUCTION_DETAIL(r.digitalContentId)}>{t('profile.viewProduction')}</Link><span className="flex items-center gap-1 font-bold text-gold"><Star className="h-4 w-4 fill-gold" />{r.value}</span></div>
              {r.review && <p className="mt-2 whitespace-pre-wrap text-sm">{r.review}</p>}
              <p className="mt-1 text-xs text-muted">{formatDate(r.date, i18n.language)}</p>
            </li>
          ))}
        </ul>
      );
    }
    return <div className="grid grid-cols-2 gap-x-4 gap-y-6 sm:grid-cols-4 lg:grid-cols-6">{(list.data as unknown as DigitalContent[]).map((p) => <ProductionCard key={p.id} item={p} />)}</div>;
  };

  return (
    <div className="container-page py-8">
      <header className="motif flex flex-col items-center gap-5 rounded-[2rem] border border-gold/40 bg-surface p-6 text-center sm:flex-row sm:text-start">
        <span className="flex h-24 w-24 shrink-0 items-center justify-center rounded-full border-2 border-gold bg-gold/10 text-4xl font-extrabold text-gold" aria-hidden>{name[0]?.toUpperCase()}</span>
        <div className="flex-1">
          <h1 className="text-3xl font-extrabold">{name}</h1>
          <p className="text-muted">@{u.userName}</p>
          <p className="mt-1 text-sm text-muted">{[country ? t(`countries.${country}`, { defaultValue: country.replace(/_/g, ' ') }) : null, u.age ? t('profile.age', { count: u.age }) : null].filter(Boolean).join(' • ')}</p>
        </div>
        <div className="w-full sm:w-80"><UserStats user={u} /></div>
      </header>
      <div className="no-scrollbar mt-8 flex gap-2 overflow-x-auto" role="tablist">
        {LIST_KINDS.map((k) => (
          <button key={k} role="tab" aria-selected={tab === k} onClick={() => setPicked(k)} className={`chip ${tab === k ? 'chip-active' : ''}`}>
            {!isListPublic(u, k) && <Lock className="h-3 w-3" aria-hidden />}{t(`users.tabs.${k}`)}
          </button>
        ))}
      </div>
      <div className="mt-6" role="tabpanel">{panel()}</div>
    </div>
  );
}
