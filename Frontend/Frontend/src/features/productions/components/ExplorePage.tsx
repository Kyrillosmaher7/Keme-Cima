import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { LayoutGrid, List, Search, X } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { CATALOGUE_YEARS, CONTENT_TYPES, SORT_OPTIONS, type ContentType, type SortOption } from '@/core/constants';
import { useDebounce } from '@/core/hooks/useDebounce';
import { Pagination } from '@/shared/ui/Pagination';
import { useGenres } from '@/features/genres/hooks/useGenres';
import { useExplore, type ExploreParams } from '../hooks/useProductions';
import { ProductionGrid } from './ProductionGrid';

const num = (v: string | null) => { const n = Number(v); return v && Number.isFinite(n) && n > 0 ? n : null; };
const isType = (v: string | null): v is ContentType => Object.values(CONTENT_TYPES).includes(v as ContentType);
const isSort = (v: string | null): v is SortOption => Object.values(SORT_OPTIONS).includes(v as SortOption);

export default function ExplorePage() {
  const { t } = useTranslation();
  const [sp, setSp] = useSearchParams();
  const genres = useGenres();
  const [view, setView] = useState<'grid' | 'list'>('grid');
  const [text, setText] = useState(sp.get('q') ?? '');
  const debounced = useDebounce(text.trim(), 400);

  const params: ExploreParams = {
    q: sp.get('q') ?? '',
    type: isType(sp.get('type')) ? (sp.get('type') as ContentType) : '',
    genre: num(sp.get('genre')),
    from: num(sp.get('from')),
    to: num(sp.get('to')),
    minRate: num(sp.get('minRate')),
    sort: isSort(sp.get('sort')) ? (sp.get('sort') as SortOption) : SORT_OPTIONS.TOP_RATED,
    page: num(sp.get('page')) ?? 1,
  };
  const set = (patch: Record<string, string | null>) => {
    const n = new URLSearchParams(sp);
    Object.entries(patch).forEach(([k, v]) => (v ? n.set(k, v) : n.delete(k)));
    if (!('page' in patch)) n.delete('page');
    setSp(n);
  };
  useEffect(() => { if (debounced !== (sp.get('q') ?? '')) set({ q: debounced || null }); }, [debounced]); // eslint-disable-line react-hooks/exhaustive-deps

  const { data, isLoading, isFetching, error, refetch } = useExplore(params);
  const active = [
    params.type && { k: 'type', label: t(`kind.${params.type.toLowerCase()}`) },
    params.genre && { k: 'genre', label: genres.data?.find((g) => g.id === params.genre)?.name ?? String(params.genre) },
    params.from && { k: 'from', label: `≥ ${params.from}` },
    params.to && { k: 'to', label: `≤ ${params.to}` },
    params.minRate && { k: 'minRate', label: `★ ${params.minRate}+` },
    params.q && { k: 'q', label: `“${params.q}”` },
  ].filter(Boolean) as { k: string; label: string }[];
  const year = new Date().getFullYear();

  return (
    <div className="container-page py-8">
      <h1 className="text-3xl font-extrabold">{t('explore.title')}</h1>
      <div className="mt-5 grid gap-3 md:grid-cols-4 lg:grid-cols-6">
        <div className="relative md:col-span-2">
          <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted" />
          <input className="field ps-9" value={text} onChange={(e) => setText(e.target.value)} placeholder={t('explore.search')} aria-label={t('explore.search')} />
        </div>
        <select className="field" value={params.type} onChange={(e) => set({ type: e.target.value || null })} aria-label={t('explore.type')}>
          <option value="">{t('explore.allTypes')}</option>
          {Object.values(CONTENT_TYPES).map((c) => <option key={c} value={c}>{t(`kind.${c.toLowerCase()}`)}</option>)}
        </select>
        <select className="field" value={params.genre ?? ''} onChange={(e) => set({ genre: e.target.value || null })} aria-label={t('explore.genre')}>
          <option value="">{t('explore.allGenres')}</option>
          {genres.data?.map((g) => <option key={g.id} value={g.id}>{g.name}</option>)}
        </select>
        <select className="field" value={params.minRate ?? ''} onChange={(e) => set({ minRate: e.target.value || null })} aria-label={t('explore.minRating')}>
          <option value="">{t('explore.anyRating')}</option>
          {[1, 2, 3, 4].map((r) => <option key={r} value={r}>{r}+</option>)}
        </select>
        <select className="field" value={params.sort} onChange={(e) => set({ sort: e.target.value })} aria-label={t('explore.sort')}>
          {Object.values(SORT_OPTIONS).map((s) => <option key={s} value={s}>{t(`explore.sorts.${s}`)}</option>)}
        </select>
        <input className="field" type="number" min={CATALOGUE_YEARS.MIN} max={year} placeholder={t('explore.yearFrom')} aria-label={t('explore.yearFrom')} value={params.from ?? ''} onChange={(e) => set({ from: e.target.value || null })} />
        <input className="field" type="number" min={CATALOGUE_YEARS.MIN} max={year} placeholder={t('explore.yearTo')} aria-label={t('explore.yearTo')} value={params.to ?? ''} onChange={(e) => set({ to: e.target.value || null })} />
      </div>
      <div className="mt-4 flex flex-wrap items-center gap-2">
        {active.map((a) => <button key={a.k} className="chip chip-active" onClick={() => { if (a.k === 'q') setText(''); set({ [a.k]: null }); }}>{a.label}<X className="h-3 w-3" aria-label={t('common.remove')} /></button>)}
        {active.length > 0 && <button className="text-sm font-semibold text-gold hover:underline" onClick={() => { setText(''); setSp({}); }}>{t('explore.clear')}</button>}
        <div className="ms-auto flex items-center gap-3 text-sm text-muted">
          {data && <span>{t('explore.results', { count: data.totalCount })}</span>}
          <button aria-label={t('explore.grid')} aria-pressed={view === 'grid'} onClick={() => setView('grid')} className={view === 'grid' ? 'text-gold' : ''}><LayoutGrid className="h-5 w-5" /></button>
          <button aria-label={t('explore.list')} aria-pressed={view === 'list'} onClick={() => setView('list')} className={view === 'list' ? 'text-gold' : ''}><List className="h-5 w-5" /></button>
        </div>
      </div>
      <div className={`mt-6 transition-opacity ${isFetching && !isLoading ? 'opacity-60' : ''}`}>
        <ProductionGrid items={data?.items} isLoading={isLoading} error={error} onRetry={() => void refetch()} list={view === 'list'} />
      </div>
      <Pagination page={params.page} totalPages={data?.totalPages ?? 1} onChange={(p) => { set({ page: String(p) }); window.scrollTo({ top: 0, behavior: 'smooth' }); }} />
    </div>
  );
}
