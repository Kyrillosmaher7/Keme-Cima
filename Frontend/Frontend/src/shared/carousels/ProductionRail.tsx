import type { UseQueryResult } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import type { DigitalContent } from '@/core/types/api';
import { Carousel } from './Carousel';
import { ProductionCard } from '../cards/ProductionCard';
import { SectionHeader } from '../ui/SectionHeader';
import { CardSkeleton } from '../ui/Skeleton';
import { EmptyState, ErrorState } from '../ui/States';

interface Props { titleKey: string; descriptionKey?: string; to?: string; query: UseQueryResult<DigitalContent[]> }

/** Home/section rail with title, View All, skeleton, empty and error states. */
export function ProductionRail({ titleKey, descriptionKey, to, query }: Props) {
  const { t } = useTranslation();
  const { data, isLoading, isError, error, refetch } = query;
  return (
    <section className="container-page py-6">
      <SectionHeader title={t(titleKey)} description={descriptionKey ? t(descriptionKey) : undefined} to={to} />
      {isLoading ? <Carousel>{Array.from({ length: 8 }, (_, i) => <CardSkeleton key={i} />)}</Carousel>
        : isError ? <ErrorState error={error} onRetry={() => void refetch()} />
        : !data?.length ? <EmptyState titleKey="states.noProductions" />
        : <Carousel>{data.map((p) => <ProductionCard key={p.id} item={p} className="w-40 shrink-0 snap-start sm:w-44" />)}</Carousel>}
    </section>
  );
}
