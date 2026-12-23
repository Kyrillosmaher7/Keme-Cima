import { Link, useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { AwardsSection } from '@/features/awards/components/AwardsSection';
import { ROUTES } from '@/core/constants/routes';
import { celebrityName, formatDate, anyImage } from '@/core/utilities/format';
import type { CelebrityWork } from '@/core/types/api';
import { Poster } from '@/shared/ui/Poster';
import { RatingBadge } from '@/shared/ui/RatingBadge';
import { Skeleton } from '@/shared/ui/Skeleton';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { useCelebrity, useCelebrityAwards, useCelebrityWorks } from '../hooks/useCelebrities';

function groupByRole(works: CelebrityWork[]) {
  const map = new Map<string, CelebrityWork[]>();
  works.forEach((w) => map.set(w.role, [...(map.get(w.role) ?? []), w]));
  return [...map.entries()];
}

export default function CelebrityDetailPage() {
  const { t, i18n } = useTranslation();
  const { id = '' } = useParams();
  const person = useCelebrity(id);
  const works = useCelebrityWorks(id);
  const awards = useCelebrityAwards(id);
  if (person.isLoading) return <div className="container-page py-10"><Skeleton className="h-72 w-full" /></div>;
  if (person.isError || !person.data) return <div className="container-page py-10"><ErrorState error={person.error} onRetry={() => void person.refetch()} /></div>;
  const p = person.data;
  const name = celebrityName(p);
  const known = [...(works.data ?? [])].sort((a, b) => b.workRate - a.workRate).slice(0, 8);
  return (
    <div className="container-page py-8">
      <div className="grid gap-8 md:grid-cols-[16rem_1fr]">
        <Poster src={anyImage(p)} alt={name} ratio="aspect-[3/4]" className="border border-gold/40 shadow-card" />
        <div>
          <h1 className="text-3xl font-extrabold sm:text-4xl">{name}</h1>
          <dl className="mt-3 flex flex-wrap gap-x-8 gap-y-1 text-sm text-muted">
            {formatDate(p.birthDate, i18n.language) && <div><dt className="inline font-semibold text-fg">{t('celebrities.born')}: </dt><dd className="inline">{formatDate(p.birthDate, i18n.language)}</dd></div>}
            {formatDate(p.deathDate, i18n.language) && <div><dt className="inline font-semibold text-fg">{t('celebrities.died')}: </dt><dd className="inline">{formatDate(p.deathDate, i18n.language)}</dd></div>}
            {p.nationality && <div><dt className="inline font-semibold text-fg">{t('celebrities.nationality')}: </dt><dd className="inline">{p.nationality}</dd></div>}
          </dl>
          <h2 className="mt-6 text-lg font-bold">{t('celebrities.biography')}</h2>
          <p className="mt-2 max-w-prose whitespace-pre-wrap leading-relaxed text-muted">{p.bio || t('celebrities.noBio')}</p>
        </div>
      </div>

      {!!known.length && (
        <section className="mt-10">
          <h2 className="mb-4 text-2xl font-extrabold">{t('celebrities.knownFor')}</h2>
          <div className="grid grid-cols-2 gap-4 sm:grid-cols-4 lg:grid-cols-8">
            {known.map((w) => (
              <Link key={w.id} to={ROUTES.PRODUCTION_DETAIL(w.digitalContentId)} className="group block">
                <div className="relative"><Poster src={w.posterUrl} alt={w.digitalContentTitle} className="border border-transparent group-hover:border-gold/70" /><RatingBadge value={w.workRate} className="absolute start-2 top-2" /></div>
                <p className="mt-2 line-clamp-1 text-sm font-bold">{w.digitalContentTitle}</p>
                <p className="text-xs text-muted">{w.role}</p>
              </Link>
            ))}
          </div>
        </section>
      )}
      <div className="mt-10"><AwardsSection awards={awards.data} isLoading={awards.isLoading} error={awards.error} onRetry={() => void awards.refetch()} /></div>
      <section className="mt-10">
        <h2 className="mb-4 text-2xl font-extrabold">{t('celebrities.filmography')}</h2>
        {works.isLoading ? <Skeleton className="h-32 w-full" /> : works.isError ? <ErrorState error={works.error} onRetry={() => void works.refetch()} />
          : !works.data?.length ? <EmptyState titleKey="celebrities.noWorks" />
          : groupByRole(works.data).map(([role, list]) => (
            <div key={role} className="mb-6">
              <h3 className="mb-2 font-bold text-gold">{role} <span className="text-muted">({list.length})</span></h3>
              <ul className="divide-y divide-border rounded-2xl border border-border bg-surface">
                {list.map((w) => (
                  <li key={w.id}><Link to={ROUTES.PRODUCTION_DETAIL(w.digitalContentId)} className="flex items-center justify-between gap-3 px-4 py-3 hover:bg-surface-2"><span>{w.digitalContentTitle}</span><RatingBadge value={w.workRate} /></Link></li>
                ))}
              </ul>
            </div>
          ))}
      </section>
    </div>
  );
}
