import { useRef, type ClipboardEvent, type KeyboardEvent } from 'react';
import { useTranslation } from 'react-i18next';

/** Six-digit code input: auto-advance, backspace navigation, paste of the full code. Always LTR for digits. */
export function CodeInput({ value, onChange, length = 6, disabled }: { value: string; onChange: (v: string) => void; length?: number; disabled?: boolean }) {
  const { t } = useTranslation();
  const refs = useRef<(HTMLInputElement | null)[]>([]);
  const digits = Array.from({ length }, (_, i) => value[i] ?? '');
  const focus = (i: number) => refs.current[Math.max(0, Math.min(length - 1, i))]?.focus();
  const set = (i: number, d: string) => { const arr = [...digits]; arr[i] = d; onChange(arr.join('')); };

  const onKey = (i: number, e: KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Backspace' && !digits[i]) { focus(i - 1); }
    else if (e.key === 'ArrowLeft') { e.preventDefault(); focus(i - 1); }
    else if (e.key === 'ArrowRight') { e.preventDefault(); focus(i + 1); }
  };
  const onPaste = (e: ClipboardEvent) => {
    const text = e.clipboardData.getData('text').replace(/\D/g, '').slice(0, length);
    if (!text) return;
    e.preventDefault();
    onChange(text);
    focus(text.length >= length ? length - 1 : text.length);
  };
  return (
    <div dir="ltr" className="flex justify-center gap-2" onPaste={onPaste} role="group" aria-label={t('auth.codeLabel')}>
      {digits.map((d, i) => (
        <input key={i} ref={(el) => { refs.current[i] = el; }} value={d} disabled={disabled} inputMode="numeric" autoComplete={i === 0 ? 'one-time-code' : 'off'} maxLength={1}
          aria-label={t('auth.digit', { n: i + 1 })}
          onChange={(e) => { const v = e.target.value.replace(/\D/g, '').slice(-1); set(i, v); if (v) focus(i + 1); }}
          onKeyDown={(e) => onKey(i, e)} onFocus={(e) => e.target.select()}
          className="field !w-11 !px-0 text-center text-lg font-bold sm:!w-12" />
      ))}
    </div>
  );
}
