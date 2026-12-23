import type { DigitalContent } from '@/core/types/api';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { CardSkeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';

interface Props { items?: DigitalContent[]; isLoading?: boolean; error?: unknown; onRetry?: () => void; list?: boolean }

export function ProductionGrid({ items, isLoading, error, onRetry, list }: Props) {
  if (isLoading) return <div className="grid grid-cols-2 gap-4 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-6">{Array.from({ length: 12 }, (_, i) => <CardSkeleton key={i} />)}</div>;
  if (error) return <ErrorState error={error} onRetry={onRetry} />;
  if (!items?.length) return <EmptyState titleKey="states.noProductions" hintKey="states.tryFilters" />;
  return (
    <div className={list ? 'grid gap-4 md:grid-cols-2' : 'grid grid-cols-2 gap-x-4 gap-y-6 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-6'}>
      {items.map((p) => list
        ? <div key={p.id} className="flex gap-4 rounded-2xl border border-border bg-surface p-3"><ProductionCard item={p} className="w-24 shrink-0" /><p className="line-clamp-5 text-sm text-muted">{p.shortDescription}</p></div>
        : <ProductionCard key={p.id} item={p} />)}
    </div>
  );
}
