import { Trophy } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import type { Award } from '@/core/types/api';
import { Poster } from '@/shared/ui/Poster';
import { Skeleton } from '@/shared/ui/Skeleton';
import { ErrorState } from '@/shared/ui/States';

interface Props { awards?: Award[]; isLoading: boolean; error?: unknown; onRetry?: () => void }

const year = (iso: string) => { const y = new Date(iso).getFullYear(); return Number.isFinite(y) && y > 1000 ? String(y) : ''; };

/** Awards won by a person (any department) or a production (movie, series, documentary). */
export function AwardsSection({ awards, isLoading, error, onRetry }: Props) {
  const { t } = useTranslation();
  const sorted = [...(awards ?? [])].sort((a, b) => +new Date(b.awardedDate) - +new Date(a.awardedDate));
  return (
    <section aria-labelledby="awards-title">
      <h2 id="awards-title" className="mb-4 flex items-center gap-2 text-2xl font-extrabold">
        <Trophy className="h-6 w-6 text-gold" aria-hidden />{t('awards.title')}
        {!!sorted.length && <span className="text-base font-semibold text-muted">({sorted.length})</span>}
      </h2>
      {isLoading ? <Skeleton className="h-28 w-full" />
        : error ? <ErrorState error={error} onRetry={onRetry} />
        : !sorted.length ? <p className="rounded-2xl border border-dashed border-border p-4 text-sm text-muted">{t('awards.empty')}</p>
        : (
          <ul className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {sorted.map((a) => (
              <li key={a.id} className="flex gap-3 rounded-2xl border border-gold/30 bg-surface p-3">
                <Poster src={a.posterUrl} alt={a.name} ratio="aspect-square" className="w-16 shrink-0" rounded="rounded-xl" />
                <div className="min-w-0">
                  <p className="line-clamp-2 font-bold text-gold">{a.name}</p>
                  <p className="text-sm">{a.organization}</p>
                  <p className="text-xs text-muted">{[a.category, year(a.awardedDate)].filter(Boolean).join(' • ')}</p>
                </div>
              </li>
            ))}
          </ul>
        )}
    </section>
  );
}
