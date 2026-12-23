import { useState } from 'react';
import { Star } from 'lucide-react';
import { RATING } from '@/core/constants';

/** 1–10 star input operable by mouse and keyboard (radiogroup). */
export function RatingInput({ value, onChange, label }: { value: number; onChange: (v: number) => void; label: string }) {
  const [hover, setHover] = useState(0);
  const shown = hover || value;
  return (
    <div role="radiogroup" aria-label={label} className="flex flex-wrap items-center gap-0.5" onMouseLeave={() => setHover(0)}>
      {Array.from({ length: RATING.MAX }, (_, i) => i + 1).map((n) => (
        <button key={n} type="button" role="radio" aria-checked={value === n} aria-label={`${n}`}
          onMouseEnter={() => setHover(n)} onFocus={() => setHover(n)} onBlur={() => setHover(0)} onClick={() => onChange(n)}
          className="p-0.5 transition-transform hover:scale-125">
          <Star className={`h-6 w-6 ${n <= shown ? 'fill-gold text-gold' : 'text-border'}`} />
        </button>
      ))}
      <span className="ms-2 w-8 text-sm font-bold text-gold">{shown || ''}</span>
    </div>
  );
}
