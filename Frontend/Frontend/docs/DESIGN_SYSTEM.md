# Design system

## Palette (tokens in `src/styles/tokens.css`)
| Token | Dark | Light |
|---|---|---|
| bg | Deep Nile `#101D2A` | Papyrus `#F4EBDD` |
| surface | Midnight Blue `#172B3B` | warm paper `#FBF6ED` |
| surface-2 | `#20394D` | Sandstone `#E6D5B8` |
| fg | Papyrus `#F4EBDD` | Obsidian `#171717` |
| gold | Ancient Gold `#C6A15B` | deepened gold `#886622` (contrast on papyrus) |
| gold-soft | Muted Gold `#A88B53` | `#A88B53` |
| turquoise | Egyptian Turquoise `#3E8F88` | `#266C66` |
| on-gold | Obsidian | warm white |

Use Tailwind names (`bg-bg`, `bg-surface`, `text-gold`, `border-border`, `text-muted`, `text-danger`). Never hardcode hex.

## Typography
Manrope (Latin) with Cairo (Arabic); Cairo leads when `dir="rtl"`. Display and body share the family; hierarchy comes from weight (800 headings, 600 labels) and size.

## Egyptian identity (used sparingly)
- **Cartouche rating badge** — gold pill with star (`RatingBadge`).
- **Stepped-pyramid lattice** (`.motif`) — a faint pattern on the hero, auth shell, empty/fallback posters, error dialog.
- Gold hairline borders and glow on hover and focus; the pyramid logo mark.

## Motion
Hero cross-fade with staggered text, card lift (6px) and poster scale on hover, spring modals with blur backdrop, drawer slide (direction follows RTL), shared-layout nav indicator, shimmer skeletons. Reduced motion is honoured globally.

## Components
`Poster` (skeleton + fallback), `ProductionCard`, `Carousel`/`ProductionRail`, `States` (empty/error/not-available), `Modal`, `ErrorDialog`, `ConfirmDialog`, `ToastHost`, `Pagination`, `RatingInput`.
