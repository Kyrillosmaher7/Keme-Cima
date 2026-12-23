import { Search } from 'lucide-react';
import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { MIN_QUERY } from '../api/tutActions';
import { TutAvatar } from './TutAvatar';

/** Slim home-page entry to TUT: one line, sends the question to the TUT page. */
export function TutBar() {
  const { t } = useTranslation();
  const nav = useNavigate();
  const [text, setText] = useState('');
  const submit = (e: FormEvent) => {
    e.preventDefault();
    nav(text.trim().length >= MIN_QUERY ? `${ROUTES.TUT}?q=${encodeURIComponent(text.trim())}` : ROUTES.TUT);
  };
  return (
    <section className="container-page pt-5" aria-label={t('tut.title')}>
      <form onSubmit={submit} className="flex items-center gap-3 rounded-2xl border border-gold/40 bg-surface p-2 ps-3 focus-within:border-gold">
        <TutAvatar size={32} interactive={false} className="shrink-0" />
        <input value={text} onChange={(e) => setText(e.target.value)} dir="auto" maxLength={300} placeholder={t('tut.barPlaceholder')} aria-label={t('tut.barPlaceholder')} className="min-w-0 flex-1 bg-transparent py-2 text-sm outline-none placeholder:text-muted" />
        <button className="btn-gold !rounded-xl !px-4 !py-2"><Search className="h-4 w-4 sm:hidden" aria-hidden /><span className="hidden sm:inline">{t('tut.ask')}</span></button>
      </form>
    </section>
  );
}
