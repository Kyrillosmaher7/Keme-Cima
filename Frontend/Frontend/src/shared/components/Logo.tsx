export function Logo({ compact = false }: { compact?: boolean }) {
  return (
    <span className="inline-flex items-center gap-2 font-display text-xl font-extrabold tracking-tight" dir="ltr">
      <svg viewBox="0 0 64 64" className="h-8 w-8" aria-hidden>
        <path d="M32 8 56 54H8Z" fill="none" stroke="rgb(var(--gold))" strokeWidth="4" strokeLinejoin="round" />
        <path d="M32 26 44 48H20Z" fill="rgb(var(--gold) / .25)" />
        <circle cx="32" cy="38" r="4.5" fill="rgb(var(--gold))" />
      </svg>
      {!compact && <span>KEME<span className="text-gold">-</span>CIMA</span>}
    </span>
  );
}
