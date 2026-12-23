import { useParams, useSearchParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useQuery } from '@tanstack/react-query';
import { genresApi } from '../api/genresApi';
import { useGenreProductions } from '../hooks/useGenres';
import { ProductionGrid } from '@/features/productions/components/ProductionGrid';
import { Pagination } from '@/shared/ui/Pagination';
import { QUERY_KEYS } from '@/core/constants/queryKeys';

export default function GenreDetailPage() {
  const { t } = useTranslation();
  const { id } = useParams();
  const genreId = Number(id);
  const [params, setParams] = useSearchParams();
  const page = Math.max(1, Number(params.get('page')) || 1);
  const genre = useQuery({ queryKey: [...QUERY_KEYS.GENRES.ALL, genreId], queryFn: () => genresApi.byId(genreId), enabled: Number.isFinite(genreId) });
  const q = useGenreProductions(genreId, page);
  return (
    <div className="container-page py-8">
      <h1 className="text-3xl font-extrabold">{genre.data?.name ?? t('genres.title')}</h1>
      {q.data && <p className="mt-1 text-muted">{t('genres.count', { count: q.data.totalCount })}</p>}
      <div className="mt-6">
        <ProductionGrid items={q.data?.data} isLoading={q.isLoading} error={q.error} onRetry={() => void q.refetch()} />
      </div>
      <Pagination page={page} totalPages={q.data?.totalPages ?? 1} onChange={(p) => { setParams({ page: String(p) }); window.scrollTo({ top: 0 }); }} />
    </div>
  );
}
