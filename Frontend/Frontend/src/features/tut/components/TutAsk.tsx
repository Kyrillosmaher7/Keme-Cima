import { Mic, Send } from 'lucide-react';
import { useState, type FormEvent } from 'react';
import { useTranslation } from 'react-i18next';
import { MIN_QUERY } from '../api/tutActions';
import { useVoiceInput } from '../hooks/useVoiceInput';

/** One-line "ask TUT" box: text, optional voice, send. Used on the TUT page. */
export function TutAsk({ onAsk, busy = false, autoFocus = false }: { onAsk: (q: string) => void; busy?: boolean; autoFocus?: boolean }) {
  const { t } = useTranslation();
  const [text, setText] = useState('');
  const voice = useVoiceInput((spoken, final) => { setText(spoken); if (final && spoken.trim().length >= MIN_QUERY) { setText(''); onAsk(spoken); } });
  const ok = text.trim().length >= MIN_QUERY && !busy;
  const submit = (e: FormEvent) => { e.preventDefault(); if (!ok) return; onAsk(text); setText(''); };
  return (
    <form onSubmit={submit} className="flex items-center gap-2 rounded-2xl border border-gold/50 bg-surface p-2 ps-4 focus-within:border-gold">
      <input value={text} onChange={(e) => setText(e.target.value)} disabled={busy} autoFocus={autoFocus} dir="auto" maxLength={300}
        placeholder={voice.listening ? t('tut.listening') : t('tut.placeholder')} aria-label={t('tut.placeholder')}
        className="min-w-0 flex-1 bg-transparent py-2 text-base outline-none placeholder:text-muted" />
      {voice.supported && (
        <button type="button" onClick={() => (voice.listening ? voice.stop() : voice.start())} aria-pressed={voice.listening} aria-label={t('tut.voice')}
          className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl ${voice.listening ? 'animate-pulse bg-danger text-on-gold' : 'text-muted hover:text-gold'}`}><Mic className="h-5 w-5" /></button>
      )}
      <button className="btn-gold !rounded-xl" disabled={!ok} aria-label={t('tut.send')}><span className="hidden sm:inline">{t('tut.cta')}</span><Send className="rtl-flip h-4 w-4" /></button>
    </form>
  );
}
