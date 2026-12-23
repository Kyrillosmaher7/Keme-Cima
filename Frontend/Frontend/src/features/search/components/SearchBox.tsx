import { useEffect, useId, useMemo, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Search, Loader2, Film, User, Tag } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { useDebounce } from '@/core/hooks/useDebounce';
import { ROUTES } from '@/core/constants/routes';
import { celebrityName } from '@/core/utilities/format';
import { useGlobalSearch } from '../hooks/useSearch';

interface Row { key: string; label: string; sub?: string; to: string; icon: typeof Film; group: string }

/** Combobox with debounced suggestions grouped by category and full keyboard navigation. */
export function SearchBox({ onNavigate }: { onNavigate?: () => void }) {
  const { t } = useTranslation();
  const nav = useNavigate();
  const [text, setText] = useState('');
  const [open, setOpen] = useState(false);
  const [active, setActive] = useState(-1);
  const term = useDebounce(text.trim(), 300);
  const { data, isFetching } = useGlobalSearch(term, 5);
  const listId = useId();
  const box = useRef<HTMLDivElement>(null);

  const rows: Row[] = useMemo(() => {
    if (!data) return [];
    return [
      ...data.productions.map((p) => ({ key: `p${p.id}`, label: p.title, sub: String(p.releaseYear || ''), to: ROUTES.PRODUCTION_DETAIL(p.id), icon: Film, group: t('search.productions') })),
      ...data.celebrities.map((c) => ({ key: `c${c.id}`, label: celebrityName(c), to: ROUTES.CELEBRITY_DETAIL(c.id), icon: User, group: t('search.people') })),
      ...data.genres.map((g) => ({ key: `g${g.id}`, label: g.name, to: ROUTES.GENRE_DETAIL(g.id), icon: Tag, group: t('search.genres') })),
    ];
  }, [data, t]);

  useEffect(() => { setActive(-1); }, [term]);
  useEffect(() => {
    const h = (e: MouseEvent) => { if (!box.current?.contains(e.target as Node)) setOpen(false); };
    document.addEventListener('mousedown', h);
    return () => document.removeEventListener('mousedown', h);
  }, []);

  const go = (to: string) => { setOpen(false); setText(''); onNavigate?.(); nav(to); };
  const submit = () => { if (active >= 0 && rows[active]) return go(rows[active].to); if (text.trim()) go(`${ROUTES.SEARCH}?q=${encodeURIComponent(text.trim())}`); };

  let lastGroup = '';
  return (
    <div ref={box} className="relative w-full">
      <Search className="pointer-events-none absolute start-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted" aria-hidden />
      <input
        role="combobox" aria-expanded={open && term.length >= 2} aria-controls={listId} aria-autocomplete="list" aria-activedescendant={active >= 0 ? `${listId}-${active}` : undefined}
        className="field !rounded-full ps-9 pe-9" value={text} placeholder={t('search.placeholder')} aria-label={t('search.placeholder')}
        onChange={(e) => { setText(e.target.value); setOpen(true); }} onFocus={() => setOpen(true)}
        onKeyDown={(e) => {
          if (e.key === 'ArrowDown') { e.preventDefault(); setActive((a) => Math.min(rows.length - 1, a + 1)); }
          else if (e.key === 'ArrowUp') { e.preventDefault(); setActive((a) => Math.max(-1, a - 1)); }
          else if (e.key === 'Enter') { e.preventDefault(); submit(); }
          else if (e.key === 'Escape') setOpen(false);
        }}
      />
      {isFetching && <Loader2 className="absolute end-3 top-1/2 h-4 w-4 -translate-y-1/2 animate-spin text-gold" aria-label={t('common.loading')} />}
      {open && term.length >= 2 && (
        <div id={listId} role="listbox" className="absolute inset-x-0 top-full z-50 mt-2 max-h-[70vh] overflow-auto rounded-2xl border border-gold/40 bg-surface p-2 shadow-card">
          {!isFetching && !rows.length && <p className="p-3 text-sm text-muted">{t('search.noResults', { term })}</p>}
          {rows.map((r, i) => {
            const header = r.group !== lastGroup ? (lastGroup = r.group) : null;
            return (
              <div key={r.key}>
                {header && <p className="px-3 pb-1 pt-2 text-xs font-bold text-gold">{header}</p>}
                <button id={`${listId}-${i}`} role="option" aria-selected={i === active} onMouseEnter={() => setActive(i)} onClick={() => go(r.to)}
                  className={`flex w-full items-center gap-3 rounded-xl px-3 py-2 text-start text-sm ${i === active ? 'bg-gold/15' : ''}`}>
                  <r.icon className="h-4 w-4 shrink-0 text-gold" aria-hidden /><span className="flex-1 truncate">{r.label}</span>{r.sub && <span className="text-xs text-muted">{r.sub}</span>}
                </button>
              </div>
            );
          })}
          {rows.length > 0 && <button onClick={() => go(`${ROUTES.SEARCH}?q=${encodeURIComponent(term)}`)} className="mt-1 w-full rounded-xl px-3 py-2 text-start text-sm font-semibold text-gold hover:bg-gold/10">{t('search.seeAll', { term })}</button>}
        </div>
      )}
    </div>
  );
}
