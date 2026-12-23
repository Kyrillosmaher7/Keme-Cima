import type { Config } from 'tailwindcss';

// All colors resolve to CSS variables defined in src/styles/tokens.css
const token = (name: string) => `rgb(var(--${name}) / <alpha-value>)`;

export default {
  darkMode: ['class', '[data-theme="dark"]'],
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        bg: token('bg'),
        surface: token('surface'),
        'surface-2': token('surface-2'),
        border: token('border'),
        fg: token('fg'),
        muted: token('muted'),
        gold: token('gold'),
        'gold-soft': token('gold-soft'),
        turquoise: token('turquoise'),
        danger: token('danger'),
        'on-gold': token('on-gold'),
      },
      fontFamily: {
        sans: ['var(--font-sans)'],
        display: ['var(--font-display)'],
      },
      boxShadow: {
        card: '0 10px 30px -12px rgb(0 0 0 / 0.55)',
        gold: '0 0 0 1px rgb(var(--gold) / 0.7), 0 12px 32px -10px rgb(var(--gold) / 0.35)',
      },
    },
  },
  plugins: [],
} satisfies Config;
