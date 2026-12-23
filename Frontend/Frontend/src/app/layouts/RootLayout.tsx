import { AnimatePresence, motion } from 'framer-motion';
import { Link, Outlet, ScrollRestoration, useLocation } from 'react-router-dom';
import { Suspense } from 'react';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { Logo } from '@/shared/components/Logo';
import { Skeleton } from '@/shared/ui/Skeleton';
import { ErrorBoundary } from '@/shared/feedback/ErrorBoundary';
import { TutLauncher } from '@/features/tut/components/TutLauncher';
import { Navbar } from './Navbar';

function Footer() {
  const { t } = useTranslation();
  return (
    <footer className="mt-16 border-t border-border bg-surface/60">
      <div className="container-page flex flex-col items-center justify-between gap-4 py-8 text-sm text-muted sm:flex-row">
        <Logo />
        <nav className="flex gap-5" aria-label={t('nav.footer')}>
          <Link to={ROUTES.EXPLORE} className="hover:text-gold">{t('nav.explore')}</Link>
          <Link to={ROUTES.GENRES} className="hover:text-gold">{t('nav.genres')}</Link>
          <Link to={ROUTES.CELEBRITIES} className="hover:text-gold">{t('nav.celebrities')}</Link>
          <Link to={ROUTES.USERS} className="hover:text-gold">{t('nav.community')}</Link>
        </nav>
        <div className="text-center sm:text-end"><p>{t('footer.tagline')}</p><p className="mt-1 text-xs opacity-70" dir="ltr" title="Build version">KEME-CIMA {__APP_BUILD__}</p></div>
      </div>
    </footer>
  );
}

export function RootLayout() {
  const { pathname } = useLocation();
  const { t } = useTranslation();
  return (
    <div className="flex min-h-screen flex-col">
      <a href="#main" className="sr-only focus:not-sr-only focus:fixed focus:start-3 focus:top-3 focus:z-[100] focus:rounded-full focus:bg-gold focus:px-4 focus:py-2 focus:text-on-gold">{t('nav.skip')}</a>
      <Navbar />
      <main id="main" className="flex-1">
        <ErrorBoundary key={pathname}>
          <AnimatePresence mode="wait" initial={false}>
            <motion.div key={pathname} initial={{ opacity: 0, y: 10 }} animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0 }} transition={{ duration: 0.22 }}>
              <Suspense fallback={<div className="container-page py-10"><Skeleton className="h-64 w-full" /></div>}><Outlet /></Suspense>
            </motion.div>
          </AnimatePresence>
        </ErrorBoundary>
      </main>
      <Footer />
      <TutLauncher />
      <ScrollRestoration />
    </div>
  );
}
