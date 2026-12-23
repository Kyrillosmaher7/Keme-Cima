import { Wand2 } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { CardSkeleton } from '@/shared/ui/Skeleton';
import { askSimilar, askTut } from '../api/tutActions';
import type { TutMessage } from '../store/tutStore';

const GRID = 'grid grid-cols-2 gap-x-3 gap-y-6 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5';

/** TUT's latest answer: one sentence plus a responsive grid of film cards (never a horizontal scroller). */
export function TutResults({ reply }: { reply: TutMessage }) {
  const { t } = useTranslation();
  const first = reply.results?.[0];
  return (
    <section aria-live="polite" className="mt-8">
      <h2 className="text-lg font-extrabold">{reply.textKey ? t(reply.textKey, reply.params) : ''}</h2>
      {reply.status === 'error' && reply.retryQuery && <button onClick={() => void askTut(reply.retryQuery as string)} className="btn-ghost mt-3">{t('common.retry')}</button>}
      {reply.status === 'pending' && <div className={`${GRID} mt-4`}>{Array.from({ length: 5 }, (_, i) => <CardSkeleton key={i} />)}</div>}
      {!!reply.results?.length && (
        <>
          <div className={`${GRID} mt-4`}>
            {reply.results.map((r) => (
              <div key={r.id} className="min-w-0">
                <ProductionCard item={r} />
                {r.matchPercent !== undefined && <p className="mt-0.5 text-xs font-bold text-turquoise">{t('tut.match', { percent: r.matchPercent })}</p>}
              </div>
            ))}
          </div>
          {first && !reply.similarTo && <button onClick={() => void askSimilar(first)} className="chip chip-active mt-5"><Wand2 className="h-3 w-3" />{t('tut.moreLike', { title: first.title })}</button>}
        </>
      )}
    </section>
  );
}
