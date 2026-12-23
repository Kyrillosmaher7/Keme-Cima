import { useRef, type ReactNode } from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { useTranslation } from 'react-i18next';

/** Horizontally scrollable rail. Scroll direction follows document direction (RTL-safe). */
export function Carousel({ children }: { children: ReactNode }) {
  const { t } = useTranslation();
  const ref = useRef<HTMLDivElement>(null);
  const by = (dir: 1 | -1) => {
    const el = ref.current; if (!el) return;
    const rtl = getComputedStyle(el).direction === 'rtl';
    el.scrollBy({ left: dir * (rtl ? -1 : 1) * el.clientWidth * 0.85, behavior: 'smooth' });
  };
  return (
    <div className="group/rail relative">
      <div ref={ref} className="no-scrollbar -mx-4 flex snap-x gap-4 overflow-x-auto px-4 pb-3 sm:-mx-6 sm:px-6">{children}</div>
      <button onClick={() => by(-1)} aria-label={t('common.previous')} className="absolute start-0 top-1/3 hidden h-10 w-10 -translate-y-1/2 items-center justify-center rounded-full border border-gold/50 bg-bg/90 text-gold opacity-0 transition-opacity focus-visible:opacity-100 group-hover/rail:opacity-100 md:flex"><ChevronLeft className="rtl-flip h-5 w-5" /></button>
      <button onClick={() => by(1)} aria-label={t('common.next')} className="absolute end-0 top-1/3 hidden h-10 w-10 -translate-y-1/2 items-center justify-center rounded-full border border-gold/50 bg-bg/90 text-gold opacity-0 transition-opacity focus-visible:opacity-100 group-hover/rail:opacity-100 md:flex"><ChevronRight className="rtl-flip h-5 w-5" /></button>
    </div>
  );
}
