import { useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { Search } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { useState } from 'react';
import { useDebounce } from '@/core/hooks/useDebounce';
import { Pagination } from '@/shared/ui/Pagination';
import { Skeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { useCelebrityList, useCelebritySearch, useDepartments } from '../hooks/useCelebrities';
import { CelebrityCard } from './CelebrityCard';

const PAGE = 24;
export default function CelebritiesPage() {
  const { t } = useTranslation();
  const [params, setParams] = useSearchParams();
  const departments = useDepartments();
  const dept = params.get('dept') ?? departments.data?.[0]?.id;
  const page = Math.max(1, Number(params.get('page')) || 1);
  const [text, setText] = useState(params.get('q') ?? '');
  const q = useDebounce(text, 400);
  const searching = q.trim().length >= 2;
  const list = useCelebrityList(searching ? undefined : dept, page);
  const search = useCelebritySearch(searching ? q.trim() : '');

  useEffect(() => {
    const next = new URLSearchParams(params);
    if (searching) next.set('q', q.trim()); else next.delete('q');
    if (next.toString() !== params.toString()) setParams(next, { replace: true });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [q]);

  const setParam = (k: string, v: string) => { const n = new URLSearchParams(params); n.set(k, v); if (k !== 'page') n.set('page', '1'); setParams(n); };
  const loading = searching ? search.isLoading : list.isLoading || departments.isLoading;
  const error = searching ? search.error : list.error ?? departments.error;
  const all = searching ? search.data ?? [] : list.data?.data ?? [];
  const items = searching ? all.slice((page - 1) * PAGE, page * PAGE) : all;
  const totalPages = searching ? Math.ceil(all.length / PAGE) : list.data?.totalPages ?? 1;

  return (
    <div className="container-page py-8">
      <h1 className="text-3xl font-extrabold">{t('celebrities.title')}</h1>
      <div className="mt-5 flex flex-col gap-4 md:flex-row md:items-center">
        <div className="relative md:w-80">
          <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted" />
          <input className="field ps-9" value={text} onChange={(e) => setText(e.target.value)} placeholder={t('celebrities.searchPlaceholder')} aria-label={t('celebrities.searchPlaceholder')} />
        </div>
        {!searching && (
          <div className="flex flex-wrap gap-2" role="tablist" aria-label={t('celebrities.department')}>
            {departments.data?.map((d) => (
              <button key={d.id} role="tab" aria-selected={d.id === dept} onClick={() => setParam('dept', d.id)} className={`chip ${d.id === dept ? 'chip-active' : ''}`}>{d.name}</button>
            ))}
          </div>
        )}
      </div>
      <div className="mt-6">
        {loading ? <div className="grid grid-cols-2 gap-4 sm:grid-cols-4 lg:grid-cols-6">{Array.from({ length: 12 }, (_, i) => <Skeleton key={i} className="aspect-[3/4]" />)}</div>
          : error ? <ErrorState error={error} onRetry={() => void (searching ? search.refetch() : list.refetch())} />
          : !items.length ? <EmptyState titleKey="celebrities.empty" />
          : <div className="grid grid-cols-2 gap-x-4 gap-y-6 sm:grid-cols-4 lg:grid-cols-6">{items.map((c) => <CelebrityCard key={c.id} person={c} />)}</div>}
      </div>
      <Pagination page={page} totalPages={totalPages} onChange={(p) => setParam('page', String(p))} />
    </div>
  );
}
