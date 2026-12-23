import { useEffect, useRef, useState } from 'react';
import { Link, NavLink, useLocation, useNavigate } from 'react-router-dom';
import { AnimatePresence, motion } from 'framer-motion';
import { Bookmark, Clock, Heart, LogOut, Menu, Moon, Settings, Sun, User as UserIcon, X, Languages } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { LANGUAGES, THEMES } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { useAuthStore } from '@/core/auth/authStore';
import { useThemeStore } from '@/core/theme/themeStore';
import { setLanguage } from '@/core/localization/i18n';
import { Logo } from '@/shared/components/Logo';
import { authApi } from '@/features/authentication/api/authApi';
import { SearchBox } from '@/features/search/components/SearchBox';
import { useQueryClient } from '@tanstack/react-query';

const LINKS = [
  { to: ROUTES.HOME, key: 'nav.home', end: true }, { to: ROUTES.EXPLORE, key: 'nav.explore' },
  { to: ROUTES.GENRES, key: 'nav.genres' }, { to: ROUTES.CELEBRITIES, key: 'nav.celebrities' }, { to: ROUTES.USERS, key: 'nav.community' }, { to: ROUTES.TUT, key: 'nav.tut' },
] as const;

export function Navbar() {
  const { t, i18n } = useTranslation();
  const { isAuthenticated, user } = useAuth();
  const { theme, toggle } = useThemeStore();
  const [drawer, setDrawer] = useState(false);
  const [menu, setMenu] = useState(false);
  const loc = useLocation();
  const nav = useNavigate();
  const qc = useQueryClient();
  const clear = useAuthStore((s) => s.clear);
  const menuRef = useRef<HTMLDivElement>(null);
  const isAr = i18n.language === LANGUAGES.AR;

  useEffect(() => { setDrawer(false); setMenu(false); }, [loc.pathname]);
  useEffect(() => {
    const h = (e: MouseEvent) => { if (!menuRef.current?.contains(e.target as Node)) setMenu(false); };
    document.addEventListener('mousedown', h);
    return () => document.removeEventListener('mousedown', h);
  }, []);

  const logout = () => {
    const refresh = useAuthStore.getState().session?.refreshToken;
    if (refresh) void authApi.logout(refresh).catch(() => undefined); // revoke server-side; local sign-out never waits on it
    clear(); qc.clear(); nav(ROUTES.HOME);
  };
  const linkCls = ({ isActive }: { isActive: boolean }) => `relative px-1 py-2 text-sm font-semibold transition-colors ${isActive ? 'text-gold' : 'text-fg/80 hover:text-fg'}`;

  return (
    <header className="sticky top-0 z-40 border-b border-border/70 bg-bg/85 backdrop-blur-lg">
      <div className="container-page flex h-16 items-center gap-4">
        <button className="md:hidden" onClick={() => setDrawer(true)} aria-label={t('nav.menu')}><Menu className="h-6 w-6" /></button>
        <Link to={ROUTES.HOME} aria-label="KEME-CIMA"><Logo /></Link>
        <nav className="ms-6 hidden gap-5 md:flex" aria-label={t('nav.main')}>
          {LINKS.map((l) => (
            <NavLink key={l.to} to={l.to} end={'end' in l} className={linkCls}>
              {({ isActive }) => <>{t(l.key)}{isActive && <motion.span layoutId="nav-indicator" className="absolute inset-x-0 -bottom-[13px] h-0.5 rounded bg-gold" />}</>}
            </NavLink>
          ))}
        </nav>
        <div className="ms-auto hidden w-full max-w-xs lg:block"><SearchBox /></div>
        <div className="ms-auto flex items-center gap-1 lg:ms-0">
          <button className="rounded-full p-2 hover:bg-surface-2" onClick={() => setLanguage(isAr ? LANGUAGES.EN : LANGUAGES.AR)} aria-label={isAr ? 'English' : 'العربية'} title={isAr ? 'English' : 'العربية'}><Languages className="h-5 w-5" /></button>
          <button className="rounded-full p-2 hover:bg-surface-2" onClick={toggle} aria-label={t('theme.toggle')}>
            <AnimatePresence mode="wait" initial={false}>
              <motion.span key={theme} initial={{ rotate: -90, opacity: 0 }} animate={{ rotate: 0, opacity: 1 }} exit={{ rotate: 90, opacity: 0 }} transition={{ duration: 0.2 }} className="block">
                {theme === THEMES.DARK ? <Sun className="h-5 w-5" /> : <Moon className="h-5 w-5" />}
              </motion.span>
            </AnimatePresence>
          </button>
          {isAuthenticated ? (
            <div className="relative" ref={menuRef}>
              <button onClick={() => setMenu((m) => !m)} aria-haspopup="menu" aria-expanded={menu} aria-label={t('nav.account')} className="flex h-9 w-9 items-center justify-center rounded-full border border-gold/60 bg-gold/10 font-bold text-gold">{(user?.userName || '?')[0]?.toUpperCase()}</button>
              <AnimatePresence>
                {menu && (
                  <motion.div role="menu" initial={{ opacity: 0, y: -8, scale: 0.97 }} animate={{ opacity: 1, y: 0, scale: 1 }} exit={{ opacity: 0, y: -8 }} className="absolute end-0 top-full mt-2 w-52 rounded-2xl border border-gold/40 bg-surface p-1.5 shadow-card">
                    {[{ to: ROUTES.PROFILE, i: UserIcon, k: 'nav.profile' }, { to: ROUTES.WATCHLIST, i: Bookmark, k: 'nav.watchlist' }, { to: ROUTES.FAVORITES, i: Heart, k: 'nav.favorites' }, { to: ROUTES.HISTORY, i: Clock, k: 'nav.history' }, { to: ROUTES.SETTINGS, i: Settings, k: 'nav.settings' }].map((m) => (
                      <Link key={m.to} role="menuitem" to={m.to} className="flex items-center gap-3 rounded-xl px-3 py-2 text-sm hover:bg-gold/10"><m.i className="h-4 w-4 text-gold" />{t(m.k)}</Link>
                    ))}
                    <button role="menuitem" onClick={logout} className="flex w-full items-center gap-3 rounded-xl px-3 py-2 text-sm text-danger hover:bg-danger/10"><LogOut className="h-4 w-4" />{t('auth.logout')}</button>
                  </motion.div>
                )}
              </AnimatePresence>
            </div>
          ) : (
            <Link to={ROUTES.LOGIN} className="btn-gold !px-4 !py-2">{t('auth.login')}</Link>
          )}
        </div>
      </div>
      <div className="container-page pb-3 lg:hidden"><SearchBox /></div>

      <AnimatePresence>
        {drawer && (
          <motion.div className="fixed inset-0 z-50 md:hidden" initial={{ opacity: 0 }} animate={{ opacity: 1 }} exit={{ opacity: 0 }}>
            <div className="absolute inset-0 bg-[rgb(var(--scrim)/0.7)] backdrop-blur-sm" onClick={() => setDrawer(false)} />
            <motion.aside initial={{ x: isAr ? '100%' : '-100%' }} animate={{ x: 0 }} exit={{ x: isAr ? '100%' : '-100%' }} transition={{ type: 'tween', duration: 0.25 }}
              className="absolute inset-y-0 start-0 w-72 border-e border-gold/30 bg-surface p-5" role="dialog" aria-modal="true" aria-label={t('nav.menu')}>
              <div className="mb-6 flex items-center justify-between"><Logo /><button onClick={() => setDrawer(false)} aria-label={t('common.close')}><X className="h-5 w-5" /></button></div>
              <nav className="flex flex-col gap-1">
                {[...LINKS, ...(isAuthenticated ? [{ to: ROUTES.WATCHLIST, key: 'nav.watchlist' }, { to: ROUTES.FAVORITES, key: 'nav.favorites' }, { to: ROUTES.HISTORY, key: 'nav.history' }, { to: ROUTES.PROFILE, key: 'nav.profile' }] : [])].map((l) => (
                  <NavLink key={l.to} to={l.to} end={l.to === ROUTES.HOME} className={({ isActive }) => `rounded-xl px-3 py-3 font-semibold ${isActive ? 'bg-gold/15 text-gold' : ''}`}>{t(l.key)}</NavLink>
                ))}
              </nav>
            </motion.aside>
          </motion.div>
        )}
      </AnimatePresence>
    </header>
  );
}
