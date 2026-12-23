import { Film } from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';
import { imageCandidates } from '@/core/utilities/format';
import { logger } from '@/core/logging/logger';

interface Props { src?: string | null; alt: string; className?: string; ratio?: string; rounded?: string }

/**
 * Image with skeleton while loading and a polished fallback (never a broken-image icon).
 * Tries alternative URLs before giving up and logs the failing URLs in the console (`image failed`) to ease diagnosis.
 */
export function Poster({ src: rawSrc, alt, className = '', ratio = 'aspect-[2/3]', rounded = 'rounded-2xl' }: Props) {
  const candidates = useMemo(() => imageCandidates(rawSrc), [rawSrc]);
  const [index, setIndex] = useState(0);
  const [loaded, setLoaded] = useState(false);
  useEffect(() => { setIndex(0); setLoaded(false); }, [rawSrc]);
  const src = candidates[index];
  const failed = !src;
  return (
    <div className={`relative overflow-hidden bg-surface-2 ${ratio} ${rounded} ${className}`}>
      {src && (
        <img key={src} src={src} alt={alt} loading="lazy" decoding="async" referrerPolicy="no-referrer"
          onLoad={() => setLoaded(true)}
          onError={() => { if (index + 1 >= candidates.length) logger.warn('image failed', { urls: candidates }); setIndex((i) => i + 1); }}
          className={`h-full w-full object-cover transition-opacity duration-500 ${loaded ? 'opacity-100' : 'opacity-0'}`} />
      )}
      {src && !loaded && <div className="shimmer absolute inset-0" />}
      {failed && (
        <div className="motif absolute inset-0 flex flex-col items-center justify-center gap-2 border border-gold/20 p-3 text-center">
          <Film className="h-7 w-7 text-gold/70" aria-hidden />
          <span className="line-clamp-3 text-xs text-muted">{alt}</span>
        </div>
      )}
    </div>
  );
}
