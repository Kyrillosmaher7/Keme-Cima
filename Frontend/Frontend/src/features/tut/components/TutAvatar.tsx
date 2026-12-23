import { animate, motion, useMotionValue, useSpring, useTransform } from 'framer-motion';
import { useEffect, useId } from 'react';

export type TutMood = 'idle' | 'thinking' | 'listening' | 'speaking';

const LAYER = 'absolute inset-0 h-full w-full';
const dark = 'rgb(var(--bg))';

/**
 * TUT, KEME-CIMA's golden-mask guide, built as stacked SVG layers in real CSS 3D space (preserve-3d + translateZ).
 * The mask tilts toward the cursor with spring physics, the pupils follow it, and the mood drives the animation:
 * idle (floating), thinking (swaying, glowing eyes, orbiting ring), listening (pulsing halo), speaking (nodding).
 */
export function TutAvatar({ size = 160, mood = 'idle', interactive = true, className = '' }: { size?: number; mood?: TutMood; interactive?: boolean; className?: string }) {
  const uid = useId().replace(/:/g, '');
  const mx = useMotionValue(0);
  const my = useMotionValue(0);
  const sx = useSpring(mx, { stiffness: 120, damping: 16 });
  const sy = useSpring(my, { stiffness: 120, damping: 16 });
  const rotateY = useTransform(sx, [-1, 1], [-16, 16]);
  const rotateX = useTransform(sy, [-1, 1], [11, -11]);
  const pupilX = useTransform(sx, [-1, 1], [-3.2, 3.2]);
  const pupilY = useTransform(sy, [-1, 1], [-2, 2]);
  const sway = useMotionValue(0);
  const nod = useMotionValue(0);

  useEffect(() => {
    if (!interactive) return;
    const move = (e: PointerEvent) => { mx.set((e.clientX / window.innerWidth - 0.5) * 2); my.set((e.clientY / window.innerHeight - 0.5) * 2); };
    window.addEventListener('pointermove', move, { passive: true });
    return () => window.removeEventListener('pointermove', move);
  }, [interactive, mx, my]);

  useEffect(() => {
    const controls = [
      mood === 'thinking' ? animate(sway, [-14, 14], { duration: 1.4, repeat: Infinity, repeatType: 'mirror', ease: 'easeInOut' }) : animate(sway, 0, { duration: 0.4 }),
      mood === 'speaking' ? animate(nod, [0, 6], { duration: 0.35, repeat: Infinity, repeatType: 'mirror', ease: 'easeInOut' }) : animate(nod, 0, { duration: 0.3 }),
    ];
    return () => controls.forEach((c) => c.stop());
  }, [mood, sway, nod]);

  const ry = useTransform([rotateY, sway], (v: number[]) => v[0] + v[1]);
  const rx = useTransform([rotateX, nod], (v: number[]) => v[0] + v[1]);
  const glow = mood === 'thinking' || mood === 'listening';

  return (
    <div className={`relative select-none overflow-hidden ${className}`} style={{ width: size, height: size * 1.25, perspective: 760 }} role="img" aria-label="TUT">
      {/* halo behind the mask */}
      <motion.div className="absolute inset-0 rounded-full" style={{ background: 'radial-gradient(closest-side, rgb(var(--gold) / .38), transparent 72%)' }}
        animate={glow ? { scale: [1, 1.14, 1], opacity: [0.7, 1, 0.7] } : { scale: 1, opacity: 0.7 }} transition={{ duration: 1.6, repeat: glow ? Infinity : 0 }} />
      {mood === 'thinking' && (
        <motion.svg viewBox="0 0 100 100" className="absolute inset-[3%] h-[94%] w-[94%]" animate={{ rotate: 360 }} transition={{ duration: 7, repeat: Infinity, ease: 'linear' }} aria-hidden>
          <circle cx="50" cy="50" r="47" fill="none" stroke="rgb(var(--gold))" strokeWidth="0.6" strokeDasharray="2 5" />
          <circle cx="50" cy="3" r="2.2" fill="rgb(var(--turquoise))" />
        </motion.svg>
      )}
      <motion.div className="absolute inset-0" style={{ transformStyle: 'preserve-3d', rotateY: ry, rotateX: rx }}
        animate={{ y: mood === 'idle' ? [0, -7, 0] : 0 }} transition={{ duration: 3.6, repeat: mood === 'idle' ? Infinity : 0, ease: 'easeInOut' }}>
        <svg viewBox="0 0 200 250" width="0" height="0" aria-hidden>
          <defs>
            <linearGradient id={`g${uid}`} x1="0" y1="0" x2="1" y2="1"><stop offset="0" stopColor="rgb(var(--gold))" /><stop offset="0.55" stopColor="rgb(var(--gold-soft))" /><stop offset="1" stopColor="rgb(var(--gold))" /></linearGradient>
            <linearGradient id={`f${uid}`} x1="0.2" y1="0" x2="0.8" y2="1"><stop offset="0" stopColor="rgb(var(--fg))" stopOpacity="0.55" /><stop offset="0.35" stopColor="rgb(var(--gold))" /><stop offset="1" stopColor="rgb(var(--gold-soft))" /></linearGradient>
            <clipPath id={`n${uid}`}><path d="M100 10C60 10 38 46 36 94L24 198C44 212 66 214 82 210L84 126H116L118 210C134 214 156 212 176 198L164 94C162 46 140 10 100 10Z" /></clipPath>
          </defs>
        </svg>

        {/* collar (back) */}
        <svg viewBox="0 0 200 250" className={LAYER} style={{ transform: 'translateZ(4px)' }} aria-hidden>
          {[0, 1, 2].map((i) => (
            <path key={i} d={`M${22 + i * 10} ${206 + i * 3}Q100 ${262 - i * 6} ${178 - i * 10} ${206 + i * 3}`} fill="none" strokeWidth="8" strokeLinecap="round"
              stroke={i % 2 ? 'rgb(var(--turquoise))' : `url(#g${uid})`} strokeDasharray={i === 1 ? '3 6' : undefined} />
          ))}
        </svg>
        {/* nemes headdress with stripes */}
        <svg viewBox="0 0 200 250" className={LAYER} style={{ transform: 'translateZ(14px)' }} aria-hidden>
          <path d="M100 10C60 10 38 46 36 94L24 198C44 212 66 214 82 210L84 126H116L118 210C134 214 156 212 176 198L164 94C162 46 140 10 100 10Z" fill={`url(#g${uid})`} stroke={dark} strokeOpacity="0.55" strokeWidth="2" />
          <g clipPath={`url(#n${uid})`}>
            {Array.from({ length: 17 }, (_, i) => <path key={i} d={`M10 ${14 + i * 13}Q100 ${2 + i * 13} 190 ${14 + i * 13}`} fill="none" stroke="rgb(var(--turquoise))" strokeWidth="5.5" strokeOpacity="0.92" />)}
          </g>
        </svg>
        {/* face */}
        <svg viewBox="0 0 200 250" className={LAYER} style={{ transform: 'translateZ(34px)' }} aria-hidden>
          <path d="M100 52C74 52 62 78 62 108c0 38 18 62 38 68 20-6 38-30 38-68 0-30-12-56-38-56Z" fill={`url(#f${uid})`} stroke={dark} strokeOpacity="0.5" strokeWidth="2" />
          <path d="M93 174h14l-2 32q-5 8-10 0Z" fill="rgb(var(--turquoise))" stroke={dark} strokeOpacity="0.5" strokeWidth="1.5" />
        </svg>
        {/* eyes, brows, nose, mouth */}
        <svg viewBox="0 0 200 250" className={LAYER} style={{ transform: 'translateZ(50px)' }} aria-hidden>
          <path d="M66 94Q82 82 97 93M103 93Q118 82 134 94" fill="none" stroke={dark} strokeWidth="5" strokeLinecap="round" />
          {[83, 117].map((cx, i) => (
            <g key={cx}>
              <path d={`M${cx - 15} 106Q${cx} 94 ${cx + 15} 106Q${cx} 116 ${cx - 15} 106Z`} fill="rgb(var(--fg))" stroke={dark} strokeWidth="2.2" />
              <path d={i === 0 ? 'M68 106L56 113' : 'M132 106L144 113'} stroke={dark} strokeWidth="2.6" strokeLinecap="round" />
              <motion.circle cx={cx} cy={105.5} r={4.6} fill={glow ? 'rgb(var(--turquoise))' : dark} style={{ x: pupilX, y: pupilY }} animate={glow ? { opacity: [1, 0.55, 1] } : { opacity: 1 }} transition={{ duration: 0.9, repeat: glow ? Infinity : 0 }} />
            </g>
          ))}
          <path d="M100 110L95 134Q100 139 105 134Z" fill="rgb(var(--gold-soft))" stroke={dark} strokeOpacity="0.45" strokeWidth="1.4" />
          <motion.path d="M89 151Q100 158 111 151Q100 163 89 151Z" fill="rgb(var(--danger))" fillOpacity="0.75" stroke={dark} strokeOpacity="0.4" strokeWidth="1.2"
            animate={mood === 'speaking' ? { d: ['M89 151Q100 158 111 151Q100 163 89 151Z', 'M89 150Q100 164 111 150Q100 174 89 150Z', 'M89 151Q100 158 111 151Q100 163 89 151Z'] } : {}} transition={{ duration: 0.4, repeat: mood === 'speaking' ? Infinity : 0 }} />
        </svg>
        {/* uraeus (cobra) on the brow, closest to the viewer */}
        <svg viewBox="0 0 200 250" className={LAYER} style={{ transform: 'translateZ(66px)' }} aria-hidden>
          <path d="M100 20c-8 6-6 15-2 22 3 6 2 9 2 12 0-3-1-6 2-12 4-7 6-16-2-22Z" fill="rgb(var(--gold))" stroke={dark} strokeOpacity="0.7" strokeWidth="1.8" />
          <circle cx="100" cy="30" r="1.8" fill={dark} />
        </svg>
      </motion.div>
    </div>
  );
}
