import { Star } from 'lucide-react';
import { RATING } from '@/core/constants';
import { formatRate } from '@/core/utilities/format';

/** Cartouche-shaped rating badge: the platform's small recurring Egyptian motif. */
export function RatingBadge({ value, count, className = '' }: { value: number; count?: number; className?: string }) {
  return (
    <span className={`inline-flex items-center gap-1 rounded-full border border-gold/60 bg-bg/80 px-2.5 py-0.5 text-xs font-bold text-gold backdrop-blur ${className}`}
      aria-label={`${formatRate(value)} / ${RATING.MAX}`}>
      <Star className="h-3 w-3 fill-gold" aria-hidden />
      {formatRate(value)}
      {count !== undefined && <span className="font-normal text-muted">({count})</span>}
    </span>
  );
}
