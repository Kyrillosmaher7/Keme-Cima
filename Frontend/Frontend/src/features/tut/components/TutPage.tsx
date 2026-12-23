import { useEffect, useRef } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { askTut } from '../api/tutActions';
import { useTutMood } from '../hooks/useTutMood';
import { useTutStore } from '../store/tutStore';
import { TutAsk } from './TutAsk';
import { TutAvatar } from './TutAvatar';
import { TutResults } from './TutResults';

const SUGGESTIONS = ['tut.s1', 'tut.s2', 'tut.s3', 'tut.s4', 'tut.s5', 'tut.s6'] as const;

export default function TutPage() {
  const { t } = useTranslation();
  const [sp, setSp] = useSearchParams();
  const messages = useTutStore((s) => s.messages);
  const clear = useTutStore((s) => s.clear);
  const mood = useTutMood();
  const q = sp.get('q');
  const asked = useRef(false);

  // A question can arrive through the URL (?q=) from the home bar; ask it once and clean the URL.
  useEffect(() => {
    if (!q || asked.current) return;
    asked.current = true;
    void askTut(q);
    setSp({}, { replace: true });
  }, [q, setSp]);

  const reply = [...messages].reverse().find((m) => m.role === 'tut');
  const recent = [...new Set(messages.filter((m) => m.role === 'user' && m.text).map((m) => m.text as string))].reverse().slice(0, 5);
  const busy = reply?.status === 'pending';

  return (
    <div className="container-page max-w-5xl py-8">
      <header className="flex items-center gap-4">
        <TutAvatar size={72} mood={mood} className="shrink-0" />
        <div className="min-w-0">
          <h1 className="text-3xl font-extrabold">{t('tut.title')}</h1>
          <p className="text-sm text-muted">{t('tut.tagline')}</p>
        </div>
      </header>
      <div className="mt-6"><TutAsk onAsk={(x) => void askTut(x)} busy={busy} autoFocus /></div>
      {!reply ? (
        <div className="mt-5 flex flex-wrap gap-2">{SUGGESTIONS.map((k) => <button key={k} onClick={() => void askTut(t(k))} className="chip hover:bg-gold/10">{t(k)}</button>)}</div>
      ) : (
        <>
          {!!recent.length && (
            <div className="mt-4 flex flex-wrap items-center gap-2 text-sm">
              <span className="text-muted">{t('tut.recent')}</span>
              {recent.map((r) => <button key={r} disabled={busy} onClick={() => void askTut(r)} className="chip max-w-full truncate">{r}</button>)}
              <button onClick={clear} className="text-xs font-semibold text-gold hover:underline">{t('tut.clear')}</button>
            </div>
          )}
          <TutResults reply={reply} />
        </>
      )}
    </div>
  );
}
