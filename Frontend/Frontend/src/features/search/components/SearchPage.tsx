import { useSearchParams, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { useGlobalSearch } from '../hooks/useSearch';
import { ProductionGrid } from '@/features/productions/components/ProductionGrid';
import { CelebrityCard } from '@/features/celebrities/components/CelebrityCard';
import { EmptyState } from '@/shared/ui/States';

export default function SearchPage() {
  const { t } = useTranslation();
  const [params] = useSearchParams();
  const q = (params.get('q') ?? '').trim();
  const { data, isLoading, error, refetch } = useGlobalSearch(q, 24);
  return (
    <div className="container-page space-y-10 py-8">
      <h1 className="text-3xl font-extrabold">{t('search.resultsFor', { term: q })}</h1>
      {q.length < 2 ? <EmptyState titleKey="search.minChars" />
        : (
          <>
            {!isLoading && !error && !data?.productions.length && !data?.celebrities.length && !data?.genres.length && <EmptyState titleKey="search.noResults" />}
            <section>
              <h2 className="mb-4 text-xl font-bold">{t('search.productions')} {data ? <span className="text-muted">({data.productionsTotal})</span> : null}</h2>
              <ProductionGrid items={data?.productions} isLoading={isLoading} error={error} onRetry={() => void refetch()} />
              {!!data && data.productionsTotal > data.productions.length && <Link className="btn-ghost mt-4" to={`${ROUTES.EXPLORE}?q=${encodeURIComponent(q)}`}>{t('search.moreInExplore')}</Link>}
            </section>
            {!!data?.celebrities.length && (
              <section><h2 className="mb-4 text-xl font-bold">{t('search.people')}</h2>
                <div className="grid grid-cols-2 gap-4 sm:grid-cols-4 lg:grid-cols-6">{data.celebrities.map((c) => <CelebrityCard key={c.id} person={c} />)}</div></section>
            )}
            {!!data?.genres.length && (
              <section><h2 className="mb-4 text-xl font-bold">{t('search.genres')}</h2>
                <div className="flex flex-wrap gap-2">{data.genres.map((g) => <Link key={g.id} className="chip" to={ROUTES.GENRE_DETAIL(g.id)}>{g.name}</Link>)}</div></section>
            )}
          </>
        )}
    </div>
  );
}
