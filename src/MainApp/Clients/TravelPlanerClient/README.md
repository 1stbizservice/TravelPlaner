# TravelPlaner → Angular Material (M3) integration

Regenerated `src/styles/` matching the TravelPlaner Design System exactly (brand palette of record: #1c77c3 / #39a9db / #40bcd8 / #f39237 / #d63230).

## Install
1. Copy `src/styles/*` into your project's `src/styles/` (replace the old files).
2. `angular.json` → `architect.build.options.styles`:
   ```json
   ["src/styles/theme.scss", "src/styles/tokens.css", "src/styles/utilities.css"]
   ```
3. Load Inter in `index.html`:
   ```html
   <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet">
   ```

## How it maps to the DS
| DS (styles.css) | Angular |
|---|---|
| `.btn-primary` (gradient + orange glow) | `<button matButton="filled">` |
| `.btn-primary.btn-lg` (hero CTA) | `matButton="filled" class="btn-lg"` |
| `.btn-secondary` (2px blue outline) | `<button matButton="outlined">` |
| `.btn-glass` (frosted, blue label, brightens on hover) | `matButton="filled" class="btn-glass"` |
| `.icon-btn-soft` (52px circle feature icon) | `class="icon-circle"` |
| `Card` | `class="card-surface card-lift"` |
| `--color-muted-foreground` #4a7a94 (light body text) | `class="text-muted"` |
| Aurora hero | `class="hero-gradient"` or `background: var(--gradient-aurora)` |

## M3-friendliness rules (this system's contract with Angular Material)
- **One root**: `@include mat.theme` on `html` in `theme.scss` emits `--mat-sys-*`; everything else reads variables — no second theme, no `mat.define-*` legacy APIs.
- **Palettes** live only in `_theme-colors.scss` (ng-generate format, seeded from the brand palette). Regenerate there, never edit roles downstream.
- **Component skins** use `mat.<component>-overrides()` tokens first; plain CSS only for what tokens can't express (gradients, glow shadows, backdrop blur, transform hovers) — kept in one marked section of `theme.scss`.
- **tokens.css** aliases theme-aware roles to `--mat-sys-*` and keeps brand literals (gradients, glass, glow) as plain custom properties, so dark mode later only requires new palettes.
- Hovers never darken: M3 state layers are suppressed on filled buttons; motion + shadow carry hover feedback (DS rule).
