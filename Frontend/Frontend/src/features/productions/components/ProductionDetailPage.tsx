import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { motion } from 'framer-motion';
import { Bookmark, BookmarkCheck, CheckCircle2, Eye, Heart, Star } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { NATIONALITY } from '@/core/constants';
import { useAuth } from '@/core/hooks/useAuth';
import { contentKind, formatRuntime, primaryImage } from '@/core/utilities/format';
import type { Series, Movie } from '@/core/types/api';
import { Poster } from '@/shared/ui/Poster';
import { RatingBadge } from '@/shared/ui/RatingBadge';
import { Skeleton } from '@/shared/ui/Skeleton';
import { Carousel } from '@/shared/carousels/Carousel';
import { ProductionCard } from '@/shared/cards/ProductionCard';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { Modal } from '@/shared/dialogs/Modal';
import { confirmAction } from '@/shared/feedback/confirmStore';
import { AwardsSection } from '@/features/awards/components/AwardsSection';
import { ReviewComposer, ReviewsSection } from '@/features/reviews/components/ReviewsSection';
import { useContentRates } from '@/features/reviews/hooks/useReviews';
import { useListActions } from '@/features/watchlist/hooks/useWatchlist';
import { useFavoriteActions } from '@/features/favorites/hooks/useFavorites';
import { entryIdOf } from '@/features/watchlist/api/watchlistApi';
import { useCredits, useEpisodes, useProduction, useProductionAwards, useSimilar } from '../hooks/useProductions';
import { useTrackClick } from '../hooks/useTrackClick';

const rise = { hidden: { opacity: 0, y: 16 }, show: { opacity: 1, y: 0 } };

function Credits({ id }: { id: string }) {
  const { t } = useTranslation();
  const q = useCredits(id);
  if (q.isLoading) return <Skeleton className="h-24 w-full" />;
  if (q.isError) return <ErrorState error={q.error} onRetry={() => void q.refetch()} />;
  if (!q.data?.length) return <EmptyState titleKey="production.noCredits" />;
  const groups = new Map<string, typeof q.data>();
  q.data.forEach((c) => groups.set(c.role, [...(groups.get(c.role) ?? []), c]));
  return (
    <div className="space-y-5">
      {[...groups.entries()].map(([role, people]) => (
        <div key={role}>
          <h3 className="mb-2 font-bold text-gold">{role}</h3>
          <div className="flex flex-wrap gap-3">
            {people.map((c) => (
              <Link key={`${role}${c.celebrityId}`} to={ROUTES.CELEBRITY_DETAIL(c.celebrityId)} className="flex w-44 items-center gap-3 rounded-2xl border border-border bg-surface p-2 hover:border-gold">
                <Poster src={c.imageUrl} alt={c.celebrityName} ratio="aspect-square" rounded="rounded-full" className="w-11 shrink-0" />
                <span className="line-clamp-2 text-sm font-semibold">{c.celebrityName}</span>
              </Link>
            ))}
          </div>
        </div>
      ))}
      <span className="sr-only">{t('production.castCrew')}</span>
    </div>
  );
}

function Episodes({ id, seasons }: { id: string; seasons: number }) {
  const { t } = useTranslation();
  const [season, setSeason] = useState(1);
  const q = useEpisodes(id, season, true);
  return (
    <div>
      <div className="mb-4 flex flex-wrap gap-2" role="tablist" aria-label={t('production.seasons')}>
        {Array.from({ length: Math.max(1, seasons) }, (_, i) => i + 1).map((n) => (
          <button key={n} role="tab" aria-selected={n === season} onClick={() => setSeason(n)} className={`chip ${n === season ? 'chip-active' : ''}`}>{t('production.season', { n })}</button>
        ))}
      </div>
      {q.isLoading ? <Skeleton className="h-40 w-full" /> : q.isError ? <ErrorState error={q.error} onRetry={() => void q.refetch()} />
        : !q.data?.length ? <EmptyState titleKey="production.noEpisodes" />
        : <ul className="space-y-3">{[...q.data].sort((a, b) => a.episodeNumber - b.episodeNumber).map((e) => (
          <li key={e.id} className="flex gap-4 rounded-2xl border border-border bg-surface p-3">
            <Poster src={primaryImage(e)} alt={e.title} ratio="aspect-video" className="w-32 shrink-0 sm:w-44" rounded="rounded-xl" />
            <div className="min-w-0"><p className="font-bold">{e.episodeNumber}. {e.title}</p><p className="text-xs text-muted">{formatRuntime(e.durationByMinutes)}</p><p className="mt-1 line-clamp-3 text-sm text-muted">{e.shortDescription}</p></div>
          </li>))}</ul>}
    </div>
  );
}

export default function ProductionDetailPage() {
  const { t } = useTranslation();
  const nav = useNavigate();
  const { id = '' } = useParams();
  const { isAuthenticated, user } = useAuth();
  const { data: p, isLoading, isError, error, refetch } = useProduction(id);
  useTrackClick(p?.id);
  const awards = useProductionAwards(id);
  const similar = useSimilar(id);
  const rates = useContentRates(id);
  const { inWatchlist, inHistory, addWatchlist, removeWatchlist, addHistory, removeHistory, watchlist, history } = useListActions();
  const fav = useFavoriteActions();
  const [rating, setRating] = useState(false);

  if (isLoading) return <div className="container-page py-10"><Skeleton className="h-96 w-full" /></div>;
  if (isError || !p) return <div className="container-page py-10"><ErrorState error={error} onRetry={() => void refetch()} /></div>;

  const kind = contentKind(p);
  const mine = rates.data?.find((r) => r.userId === user?.id || (!!user?.userName && r.userName === user.userName));
  const needLogin = (fn: () => void) => () => (isAuthenticated ? fn() : nav(ROUTES.LOGIN, { state: { from: ROUTES.PRODUCTION_DETAIL(id) } }));
  const wl = isAuthenticated && inWatchlist(id);
  const watched = isAuthenticated && inHistory(id);
  const wlEntry = entryIdOf(watchlist.data?.find((i) => i.id === id) ?? ({} as never));
  const hiEntry = entryIdOf(history.data?.find((i) => i.id === id) ?? ({} as never));
  const isFav = isAuthenticated && fav.isFavorite(id);
  const favEntry = entryIdOf(fav.favorites.data?.find((i) => i.id === id) ?? ({} as never));
  const country = NATIONALITY[p.countryOfOrigin];
  const facts: [string, string | undefined][] = [
    [t('production.type'), t(`kind.${kind}`)],
    [t('production.country'), country ? t(`countries.${country}`, { defaultValue: country }) : undefined],
    [t('production.runtime'), formatRuntime(p.durationByMinutes) || undefined],
    kind === 'movie' && (p as Movie).revenues ? [t('production.revenues'), new Intl.NumberFormat().format((p as Movie).revenues ?? 0)] : [t('production.revenues'), undefined],
    kind === 'series' ? [t('production.seasons'), String((p as Series).seasonsCount ?? '')] : ['', undefined],
    kind === 'series' ? [t('production.episodes'), String((p as Series).episodesCount ?? '')] : ['', undefined],
  ];

  return (
    <article>
      <header className="relative isolate overflow-hidden border-b border-gold/30">
        <div className="absolute inset-0 -z-10">
          {primaryImage(p) && <img src={primaryImage(p) ?? ''} referrerPolicy="no-referrer" alt="" aria-hidden className="h-full w-full scale-125 object-cover blur-2xl" />}
          <div className="absolute inset-0 bg-gradient-to-t from-bg via-bg/80 to-bg/50" /><div className="motif absolute inset-0" />
        </div>
        <motion.div initial="hidden" animate="show" variants={{ show: { transition: { staggerChildren: 0.08 } } }} className="container-page grid gap-8 py-10 md:grid-cols-[15rem_1fr]">
          <motion.div variants={rise}><Poster src={primaryImage(p)} alt={p.title} className="border-2 border-gold/60 shadow-gold" /></motion.div>
          <div>
            <motion.h1 variants={rise} className="text-3xl font-extrabold sm:text-5xl">{p.title}</motion.h1>
            <motion.div variants={rise} className="mt-3 flex flex-wrap items-center gap-3 text-sm text-muted">
              <RatingBadge value={p.rate} count={p.ratesCount} />{p.releaseYear > 0 && <span>{p.releaseYear}</span>}
              {formatRuntime(p.durationByMinutes) && <span>{formatRuntime(p.durationByMinutes)}</span>}<span>{t(`kind.${kind}`)}</span>
            </motion.div>
            <motion.div variants={rise} className="mt-3 flex flex-wrap gap-2">{p.genres?.map((g) => <Link key={g.id} to={ROUTES.GENRE_DETAIL(g.id)} className="chip">{g.name}</Link>)}</motion.div>
            <motion.p variants={rise} className="mt-5 max-w-2xl leading-relaxed">{p.shortDescription}</motion.p>
            <motion.div variants={rise} className="mt-6 flex flex-wrap gap-3">
              <button className="btn-gold" onClick={needLogin(() => setRating(true))}><Star className="h-4 w-4" />{mine ? t('actions.editRating', { value: mine.value }) : t('actions.rate')}</button>
              {wl ? (
                <button className="btn-ghost" disabled={!wlEntry || removeWatchlist.isPending} title={!wlEntry ? t('actions.removeUnavailable') : undefined} onClick={() => wlEntry && removeWatchlist.mutate(wlEntry)}><BookmarkCheck className="h-4 w-4" />{t('actions.removeWatchlist')}</button>
              ) : (
                <button className="btn-ghost" disabled={addWatchlist.isPending} onClick={needLogin(() => addWatchlist.mutate(id))}><Bookmark className="h-4 w-4" />{t('actions.addWatchlist')}</button>
              )}
              {watched ? (
                <button className="btn-ghost" disabled={!hiEntry || removeHistory.isPending} title={!hiEntry ? t('actions.removeUnavailable') : undefined}
                  onClick={async () => { if (hiEntry && await confirmAction({ titleKey: 'history.removeTitle', messageKey: 'history.removeMessage', confirmKey: 'common.remove', destructive: true })) removeHistory.mutate(hiEntry); }}>
                  <CheckCircle2 className="h-4 w-4 text-turquoise" />{t('actions.watched')}</button>
              ) : (
                <button className="btn-ghost" disabled={addHistory.isPending} onClick={needLogin(() => addHistory.mutate(id))}><Eye className="h-4 w-4" />{t('actions.markWatched')}</button>
              )}
              {isFav ? (
                <button className="btn-ghost" disabled={!favEntry || fav.remove.isPending} title={!favEntry ? t('actions.removeUnavailable') : undefined} onClick={() => favEntry && fav.remove.mutate(favEntry)}><Heart className="h-4 w-4 fill-gold text-gold" />{t('actions.unfavorite')}</button>
              ) : (
                <button className="btn-ghost" disabled={fav.add.isPending} onClick={needLogin(() => fav.add.mutate(id))}><Heart className="h-4 w-4" />{t('actions.favorite')}</button>
              )}
            </motion.div>
          </div>
        </motion.div>
      </header>

      <div className="container-page space-y-12 py-10">
        <section aria-label={t('production.details')}>
          <dl className="grid gap-x-8 gap-y-3 sm:grid-cols-2 lg:grid-cols-4">
            {facts.filter(([k, v]) => k && v).map(([k, v]) => <div key={k}><dt className="text-xs text-muted">{k}</dt><dd className="font-semibold">{v}</dd></div>)}
          </dl>
        </section>

        <section><h2 className="mb-4 text-2xl font-extrabold">{t('production.castCrew')}</h2><Credits id={id} /></section>
        <AwardsSection awards={awards.data} isLoading={awards.isLoading} error={awards.error} onRetry={() => void awards.refetch()} />
        {kind === 'series' && <section><h2 className="mb-4 text-2xl font-extrabold">{t('production.episodesTitle')}</h2><Episodes id={id} seasons={(p as Series).seasonsCount || 1} /></section>}
        {!!p.images && p.images.length > 1 && (
          <section><h2 className="mb-4 text-2xl font-extrabold">{t('production.gallery')}</h2>
            <Carousel>{p.images.map((im) => <Poster key={im.id} src={im.url} alt={p.title} ratio="aspect-video" className="w-64 shrink-0 snap-start" />)}</Carousel></section>
        )}
        <section><h2 className="mb-4 text-2xl font-extrabold">{t('reviews.title')}</h2><ReviewsSection contentId={id} /></section>
        <section>
          <h2 className="mb-4 text-2xl font-extrabold">{t('production.similar')}</h2>
          {similar.isLoading ? <Skeleton className="h-48 w-full" /> : similar.isError ? <ErrorState error={similar.error} onRetry={() => void similar.refetch()} />
            : !similar.data?.length ? <EmptyState titleKey="states.noProductions" />
            : <Carousel>{similar.data.map((s) => <ProductionCard key={s.id} item={s} className="w-40 shrink-0 snap-start sm:w-44" />)}</Carousel>}
        </section>
      </div>

      <Modal open={rating} onClose={() => setRating(false)} labelledBy="rate-title" className="!max-w-lg">
        <h2 id="rate-title" className="mb-3 text-lg font-bold">{p.title}</h2>
        <ReviewComposer contentId={id} existing={mine} onDone={() => setRating(false)} />
      </Modal>
    </article>
  );
}
