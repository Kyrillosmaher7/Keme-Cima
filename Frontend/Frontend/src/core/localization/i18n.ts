import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import en from '@/locales/en.json';
import ar from '@/locales/ar.json';
import { LANGUAGES, STORAGE_KEYS, type Language } from '../constants';

export const isLanguage = (v: unknown): v is Language => v === LANGUAGES.EN || v === LANGUAGES.AR;
export const dirOf = (l: Language) => (l === LANGUAGES.AR ? 'rtl' : 'ltr');

function saved(): Language {
  try {
    const v = localStorage.getItem(STORAGE_KEYS.LANGUAGE);
    if (isLanguage(v)) return v;
  } catch { /* ignore */ }
  return navigator.language?.toLowerCase().startsWith('ar') ? LANGUAGES.AR : LANGUAGES.EN;
}

function applyDocument(l: Language) {
  document.documentElement.lang = l;
  document.documentElement.dir = dirOf(l);
}

void i18n.use(initReactI18next).init({
  resources: { en: { translation: en }, ar: { translation: ar } },
  lng: saved(),
  fallbackLng: LANGUAGES.EN,
  interpolation: { escapeValue: false },
  returnNull: false,
});
applyDocument(i18n.language as Language);

export function setLanguage(l: Language) {
  try { localStorage.setItem(STORAGE_KEYS.LANGUAGE, l); } catch { /* ignore */ }
  applyDocument(l);
  void i18n.changeLanguage(l);
}
export default i18n;
