import { create } from 'zustand';
import { STORAGE_KEYS, THEMES, type Theme } from '../constants';

function initial(): Theme {
  try {
    const saved = localStorage.getItem(STORAGE_KEYS.THEME);
    if (saved === THEMES.LIGHT || saved === THEMES.DARK) return saved;
    return window.matchMedia('(prefers-color-scheme: light)').matches ? THEMES.LIGHT : THEMES.DARK;
  } catch {
    return THEMES.DARK;
  }
}
const apply = (t: Theme) => document.documentElement.setAttribute('data-theme', t);

interface ThemeState { theme: Theme; setTheme: (t: Theme) => void; toggle: () => void }
export const useThemeStore = create<ThemeState>((set, get) => ({
  theme: initial(),
  setTheme: (t) => {
    try { localStorage.setItem(STORAGE_KEYS.THEME, t); } catch { /* ignore */ }
    apply(t);
    set({ theme: t });
  },
  toggle: () => get().setTheme(get().theme === THEMES.DARK ? THEMES.LIGHT : THEMES.DARK),
}));
apply(useThemeStore.getState().theme);
