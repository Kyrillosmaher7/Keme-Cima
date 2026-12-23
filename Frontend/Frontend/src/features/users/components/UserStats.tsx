import { Lock } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import type { User } from '@/core/types/api';
import { countFor, isListPublic, LIST_KINDS } from '../privacy';

/** Counters are always shown (favorites, ratings, watchlist, watched); a lock marks lists whose content is private. */
export function UserStats({ user, own = false }: { user: User; own?: boolean }) {
  const { t } = useTranslation();
  return (
    <dl className="grid grid-cols-4 gap-2 text-center">
      {LIST_KINDS.map((k) => (
        <div key={k} className="rounded-xl border border-border bg-bg/60 px-1 py-2">
          <dd className="flex h-7 items-center justify-center text-lg font-extrabold text-gold">{countFor(user, k)}</dd>
          <dt className="flex items-center justify-center gap-1 truncate text-[11px] text-muted">
            {!own && !isListPublic(user, k) && <Lock className="h-3 w-3 shrink-0" aria-label={t('users.private')} />}{t(`users.stats.${k}`)}
          </dt>
        </div>
      ))}
    </dl>
  );
}
