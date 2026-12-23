import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { EARLY_CONTENT, SORT_OPTIONS } from '@/core/constants';
import { useAuth } from '@/core/hooks/useAuth';
import { ProductionRail } from '@/shared/carousels/ProductionRail';
import { useHomeSection } from '@/features/productions/hooks/useProductions';
import { TutBar } from '@/features/tut/components/TutBar';
import { Hero } from './Hero';
import { useRecommendations } from '../hooks/useRecommendations';

function Section({ id, titleKey, descKey, to }: { id: Parameters<typeof useHomeSection>[0]; titleKey: string; descKey?: string; to?: string }) {
  return <ProductionRail titleKey={titleKey} descriptionKey={descKey} to={to} query={useHomeSection(id)} />;
}

export default function HomePage() {
  const { isAuthenticated } = useAuth();
  const { t } = useTranslation();
  const top = useHomeSection('topRated');
  const rec = useRecommendations();
  const recQuery = rec as unknown as Parameters<typeof ProductionRail>[0]['query'];
  return (
    <>
      <Hero items={top.data} loading={top.isLoading} />
      <TutBar />
      {/* Always rendered so loading, errors and an empty result are visible instead of the section vanishing. */}
      {isAuthenticated ? (
        <ProductionRail titleKey="home.recommended" descriptionKey="home.recommendedDesc" query={recQuery} />
      ) : (
        <p className="container-page py-4 text-sm text-muted">
          <Link to={ROUTES.LOGIN} className="text-gold underline">{t('home.recommendedSignIn')}</Link>
        </p>
      )}
      <Section id="trending" titleKey="home.trending" descKey="home.trendingDesc" to={`${ROUTES.EXPLORE}?sort=${SORT_OPTIONS.TOP_RATED}`} />
      <Section id="newReleases" titleKey="home.newReleases" to={`${ROUTES.EXPLORE}?sort=${SORT_OPTIONS.NEWEST}`} />
      <Section id="movies" titleKey="home.popularMovies" to={`${ROUTES.EXPLORE}?type=Movie`} />
      <Section id="series" titleKey="home.popularSeries" to={`${ROUTES.EXPLORE}?type=Series`} />
      <Section id="documentaries" titleKey="home.documentaries" to={`${ROUTES.EXPLORE}?type=Documentary`} />
      <ProductionRail titleKey="home.topRated" to={`${ROUTES.EXPLORE}?sort=${SORT_OPTIONS.TOP_RATED}`} query={top} />
      <Section id="early2000s" titleKey="home.early2000s" descKey="home.early2000sDesc" to={`${ROUTES.EXPLORE}?from=${EARLY_CONTENT.FROM}&to=${EARLY_CONTENT.TO}&sort=${SORT_OPTIONS.TOP_RATED}`} />
      <Section id="recent" titleKey="home.recent" />
      <Section id="hiddenGems" titleKey="home.hiddenGems" descKey="home.hiddenGemsDesc" />
      <p className="container-page pb-10 text-xs text-muted">{t('home.footnote')}</p>
    </>
  );
}
