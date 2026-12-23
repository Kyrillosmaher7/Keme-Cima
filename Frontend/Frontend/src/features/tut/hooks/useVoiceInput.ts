import { useCallback, useEffect, useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { LANGUAGES } from '@/core/constants';

interface RecognitionEvent { results: ArrayLike<ArrayLike<{ transcript: string }> & { isFinal: boolean }> }
interface Recognition {
  lang: string; interimResults: boolean; continuous: boolean;
  onresult: ((e: RecognitionEvent) => void) | null; onend: (() => void) | null; onerror: (() => void) | null;
  start: () => void; stop: () => void;
}
type RecognitionCtor = new () => Recognition;
const ctor = (): RecognitionCtor | undefined => {
  const w = window as unknown as { SpeechRecognition?: RecognitionCtor; webkitSpeechRecognition?: RecognitionCtor };
  return w.SpeechRecognition ?? w.webkitSpeechRecognition;
};

/** Browser speech-to-text (Arabic: Egyptian, English: US). Not available in every browser; `supported` tells. */
export function useVoiceInput(onText: (text: string, final: boolean) => void) {
  const { i18n } = useTranslation();
  const [listening, setListening] = useState(false);
  const ref = useRef<Recognition | null>(null);
  const cb = useRef(onText);
  cb.current = onText;
  const supported = typeof window !== 'undefined' && !!ctor();

  const stop = useCallback(() => { ref.current?.stop(); }, []);
  const start = useCallback(() => {
    const C = ctor();
    if (!C) return;
    const r = new C();
    r.lang = i18n.language === LANGUAGES.AR ? 'ar-EG' : 'en-US';
    r.interimResults = true;
    r.continuous = false;
    r.onresult = (e) => {
      const last = e.results[e.results.length - 1];
      cb.current(Array.from(e.results).map((x) => x[0].transcript).join(' '), last.isFinal);
    };
    r.onend = () => setListening(false);
    r.onerror = () => setListening(false);
    ref.current = r;
    setListening(true);
    r.start();
  }, [i18n.language]);
  useEffect(() => () => ref.current?.stop(), []);
  return { supported, listening, start, stop };
}
