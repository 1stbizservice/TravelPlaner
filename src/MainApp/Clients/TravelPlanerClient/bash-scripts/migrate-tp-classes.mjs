#!/usr/bin/env node
// migrate-tp-classes.mjs — rename legacy class names to the tp-* system.
//
//   node migrate-tp-classes.mjs src            # dry run: report only
//   node migrate-tp-classes.mjs src --write    # apply
//   node migrate-tp-classes.mjs src --write --ext .html,.scss
//
// Scans .html .scss .css .ts, replaces whole class tokens only (so
// `listing-card` never eats `listing-card-grid`), and prints a per-file
// summary plus a list of legacy names it found no mapping for.
//
// MANUAL follow-ups the script cannot do (it prints them as warnings):
//   · `.listing-card--media` → drop it; `.tp-card` already handles media.
//   · `.tp-day--edge` → `--start` or `--end` depending on which end it is.
//   · old `--selected` / `--on` / `--disabled` modifiers → `is-*` STATE
//     classes, which must stay alongside the block class.
//   · Material `matButton` attributes on nav/auth buttons → plain <button
//     class="tp-btn …">.

import { readFileSync, writeFileSync, readdirSync, statSync } from 'node:fs';
import { join, extname } from 'node:path';

/* ── old → new ─────────────────────────────────────────────────────────────
   A value with spaces expands to multiple classes. A value of null means
   "delete this class" (its styling is now implicit).                       */
export const MAP = {
  // ---- generic utilities (old utilities.css) ----
  'glass': 'tp-glass',
  'glass-strong': 'tp-glass tp-glass--strong',
  'card-surface': 'tp-panel',
  'card-lift': 'tp-card--interactive',
  'icon-circle': 'tp-icon-circle',
  'icon-circle-sm': 'tp-icon-circle tp-icon-circle--sm',
  'container': 'tp-page',
  'stack': 'tp-stack',
  'cluster': 'tp-row tp-row--wrap',
  'grid-auto': 'tp-cards',
  'center': 'tp-center',
  'text-muted': 'tp-u-muted',
  'hero-gradient': 'tp-aurora',
  'visually-hidden': 'tp-u-sr-only',

  // ---- listing-* ----
  'listing-icon': 'tp-icon',
  'listing-icon--sm': 'tp-icon tp-icon--sm',
  'listing-icon--lg': 'tp-icon tp-icon--lg',
  'listing-icon--xl': 'tp-icon tp-icon--xl',
  'listing-btn': 'tp-btn',
  'listing-icon-btn': 'tp-icon-btn',
  'listing-grid': 'tp-cards',
  'listing-card': 'tp-card',
  'listing-card--media': null,
  'listing-card--tile': 'tp-tile',
  'listing-card__head': 'tp-card__body',
  'listing-card__title': 'tp-card__title',
  'listing-card__body': 'tp-card__subtitle',
  'listing-card__body--clamp': 'tp-card__subtitle tp-card__subtitle--clamp',
  'listing-card__accent': null,
  'listing-media': 'tp-card__media',
  'listing-media--empty': 'tp-card__placeholder',
  'listing-media__img': null,
  'listing-media__tag': 'tp-card__media-tag',
  'listing-meta': 'tp-card__meta-grid',
  'listing-meta__cell': 'tp-card__meta',
  'listing-meta__text': 'tp-u-min0',
  'listing-meta__label': 'tp-u-eyebrow',
  'listing-meta__value': 'tp-card__meta-value',
  'listing-chip': 'tp-status',
  'listing-chip--ongoing': 'tp-status tp-status--live',
  'listing-chip--planing': 'tp-status tp-status--planning',
  'listing-chip--archived': 'tp-status tp-status--archived',
  'listing-tablewrap': 'tp-table-wrap',
  'listing-table': 'tp-table',
  'listing-table__name': 'tp-table__name',
  'listing-table__sub': 'tp-table__sub',
  'listing-table__id': 'tp-table__id',
  'listing-table__num': 'tp-table__num',
  'listing-table__count': 'tp-table__num',
  'listing-table__date': 'tp-table__date',
  'listing-table__media': 'tp-table__thumb',
  'listing-table__actions': 'tp-table__actions',
  'listing-table__col--optional': 'tp-table__col-optional',
  'listing-tile__avatar': 'tp-avatar',
  'listing-tile__text': 'tp-tile__text',
  'listing-tile__name': 'tp-tile__name',
  'listing-tile__role': 'tp-tile__sub',
  'listing-tile__actions': 'tp-tile__actions',
  'listing-role': 'tp-badge',
  'listing-role--owner': 'tp-badge tp-badge--accent',
  'listing-drawer': 'tp-drawer tp-glass tp-glass--chrome',
  'listing-drawer--left': 'tp-drawer--left',
  'listing-drawer-scrim': 'tp-drawer-scrim',
  'listing-drawer__head': 'tp-drawer__head',
  'listing-drawer__headmain': 'tp-drawer__heading',
  'listing-drawer__eyebrow': 'tp-drawer__eyebrow',
  'listing-drawer__title': 'tp-drawer__title',
  'listing-drawer__sub': 'tp-drawer__sub',
  'listing-drawer__controls': 'tp-drawer__controls',
  'listing-drawer__body': 'tp-drawer__body',
  'listing-drawer__foot': 'tp-drawer__foot',
  'listing-drawer__empty': 'tp-empty',
  'listing-pagination': 'tp-pager',
  'listing-pagination__status': 'tp-pager__range',
  'listing-pagination__pages': 'tp-pager__nav',
  'listing-paginator': 'tp-pager',
  'listing-filters__field': 'tp-field',
  'listing-filters__icon-btn': 'tp-icon-btn',
  'listing-viewswitch': 'tp-segment',
  'listing-viewswitch__btn': 'tp-segment__item',
  'listing-stats': 'tp-stats',
  'listing-stats__item': 'tp-stats__item',
  'listing-stats__value': 'tp-stats__value',
  'listing-stats__label': 'tp-stats__label',
  'listing-stats__divider': 'tp-stats__divider',

  // ---- layout.css leftovers ----
  'tp-card-grid': 'tp-cards',
  'tp-card-grid--compact': 'tp-cards tp-cards--compact',
  'tp-card-grid--wide': 'tp-cards tp-cards--wide',
  'tp-card-grid--2': 'tp-cards tp-cards--2',
  'tp-card-grid--3': 'tp-cards tp-cards--3',
  'tp-card-grid--4': 'tp-cards tp-cards--4',
  'tp-card--span-2': 'tp-span-2',
  'tp-card--span-full': 'tp-span-full',
  'tp-header': 'tp-page__head',
  'tp-header__title': 'tp-page__title',
  'tp-header__subtitle': 'tp-page__subtitle',
  'tp-header__actions': 'tp-page__actions',
  'tp-main': 'tp-page__body',
  'tp-empty-note': 'tp-empty tp-empty--inline',
  'tp-eyebrow': 'tp-u-eyebrow',
  'tp-muted': 'tp-u-muted',

  // ---- filter-bar.css ----
  'tp-filter-bar': 'tp-bar tp-bar--flat',
  'tp-filter-bar__fields': 'tp-filters',
  'tp-filter-actions': 'tp-filters__actions',
  'tp-filter-actions__btn': 'tp-icon-btn tp-icon-btn--outline',
  'tp-filter-actions__btn--apply': 'tp-icon-btn--solid',
  'tp-filter-actions__btn--clear': 'tp-icon-btn--quiet',
  'tp-filter-fields': 'tp-filters__fields',
  'tp-field__label': 'tp-label tp-label--eyebrow',
  'tp-field__control': 'tp-input',
  'tp-paginator': 'tp-pager',
  'tp-paginator__label': 'tp-pager__label',
  'tp-paginator__group': 'tp-pager__nav',
  'tp-paginator__btn': 'tp-pager__btn',

  // ---- paginator component (pgn-*) ----
  'pgn': 'tp-pager tp-glass tp-glass--chrome',
  'pgn--disabled': 'is-disabled',
  'pgn__size': 'tp-pager__size',
  'pgn__label': 'tp-pager__label',
  'pgn__select-wrap': null,
  'pgn__select': 'tp-select tp-select--sm tp-select--auto',
  'pgn__range': 'tp-pager__range',
  'pgn__nav': 'tp-pager__nav',
  'pgn__btn': 'tp-pager__btn',

  // ---- icon.css buttons ----
  'tp-icon-btn--destructive': 'tp-icon-btn--danger',
  'icon-btn-danger': 'tp-icon-btn tp-icon-btn--danger',
  'tp-btn--on': 'is-active',
  'tp-view-toggle': 'tp-segment',
  'tp-view-toggle__btn': 'tp-segment__item',

  // ---- listing-dialog.css ----
  'tp-dialog__head': 'tp-dialog__header',
  'tp-dialog__foot': 'tp-dialog__footer',
  'tp-dialog__foot--end': 'tp-dialog__footer--end',
  'tp-dialog__search': 'tp-input-wrap',
  'tp-dialog__list': 'tp-dialog__body',
  'tp-dialog--compact': 'tp-dialog--sm',
  'tp-roster-row': 'tp-popover__item',
  'tp-roster-row--disabled': 'is-disabled',
  'tp-roster-row__name': null,
  'tp-roster-row__body': 'tp-grow',
  'tp-roster-row__note': 'tp-popover__note',
  'tp-room-pick': 'tp-tile',
  'tp-room-pick__count': 'tp-u-muted tp-u-sm',
  'tp-drawer-backdrop': 'tp-drawer-scrim',

  // ---- trip-browse ----
  'tp-rooms-panel': 'tp-panel',
  'tp-rooms-panel__header': 'tp-panel__head',
  'tp-rooms-panel__heading': 'tp-panel__heading',
  'tp-rooms-panel__title': 'tp-panel__title',
  'tp-rooms-panel__subtitle': 'tp-panel__subtitle',
  'tp-unassigned': 'tp-panel__strip',
  'tp-unassigned__chips': 'tp-unassigned',
  'tp-unassigned__more': 'tp-unassigned__more',
  'tp-unassigned__label': 'tp-u-eyebrow',
  'tp-unassigned__note': 'tp-u-xs tp-u-muted',
  'tp-unassigned__chip': 'tp-chip tp-chip--dashed',
  'tp-placeholder': 'tp-empty',
  'tp-placeholder__title': 'tp-empty__title',
  'tp-placeholder__hint': 'tp-empty__body',
  'tp-trips': 'tp-section',
  'tp-trip-card--selected': 'is-selected',
  'tp-trip-card__footer': 'tp-trip-card__foot',
  'tp-trip-card__actions': 'tp-row tp-row--xs',
  'tp-room-grid': 'tp-rooms',
  'tp-room-card': 'tp-room',
  'tp-room-card__head': 'tp-room__head',
  'tp-room-card__members': 'tp-room__members',
  'tp-room-card__empty': 'tp-room__empty',
  'tp-member-row': 'tp-room__member',
  'tp-member-row__name': null,
  'tp-member-remove': 'tp-icon-btn tp-icon-btn--micro',
  'tp-room-name': 'tp-input tp-input--inline',
  'tp-add-room__input': 'tp-input tp-input--sm tp-add-room__input',
  'tp-add-room__btn': 'tp-btn tp-btn--sm tp-btn--primary',
  'tp-room-table-wrap': 'tp-table-wrap tp-table-wrap--flush',
  'tp-room-table': 'tp-matrix',
  'tp-room-table__room': 'tp-matrix__room',
  'tp-room-table__name': 'tp-input tp-input--inline',
  'tp-room-table__add-col': 'tp-matrix__add-col',
  'tp-room-table__add-btn': 'tp-btn tp-btn--xs tp-btn--dashed',
  'tp-room-table__actions': 'tp-matrix__actions',
  'tp-cell-chip': 'tp-chip',
  'tp-cell-chip__name': 'tp-chip__name',
  'tp-cell-chip__remove': 'tp-icon-btn tp-icon-btn--micro',
  'tp-cell-add': 'tp-chip tp-chip--dashed',

  // ---- trip-form ----
  'tp-trip-form-scrim': 'tp-scrim tp-scrim--top',
  'tp-trip-form': 'tp-dialog tp-dialog--md tp-glass tp-glass--strong',
  'tp-trip-form__head': 'tp-dialog__header',
  'tp-trip-form__title': 'tp-dialog__title',
  'tp-trip-form__body': 'tp-dialog__body',
  'tp-trip-form__field': 'tp-field',
  'tp-trip-form__label': 'tp-label',
  'tp-trip-form__input-shell': 'tp-input-wrap',
  'tp-trip-form__pin': 'tp-input-wrap__trail tp-input-wrap__trail--action',
  'tp-trip-form__actions': 'tp-dialog__footer',
  'tp-trip-form__actions--danger': 'tp-dialog__footer--between',
  'tp-suggest': 'tp-popover',
  'tp-suggest__row': 'tp-row tp-row--xs',
  'tp-suggest__label': 'tp-popover__item',
  'tp-date-summary': 'tp-tile tp-tile--quiet',
  'tp-calendars': 'tp-cal-pair',
  'tp-calendar': 'tp-cal',
  'tp-calendar__head': 'tp-cal__head',
  'tp-calendar__month': 'tp-cal__month',
  'tp-calendar__week': 'tp-cal__week',
  'tp-calendar__weekdays': 'tp-cal__weekdays',
  'tp-calendar__weekday': 'tp-cal__weekday',
  'tp-day--edge': 'tp-day--start',      // ⚠ check each: --start or --end

  // ---- nav-bar ----
  'nav-header': 'tp-topbar',
  'nav': 'tp-topbar__inner',
  'brand': 'tp-brand',
  'nav-links': 'tp-topbar__links',
  'nav-actions': 'tp-topbar__actions',
  'nav-lang': 'tp-navlink',
  'nav-auth': 'tp-btn tp-btn--sm',
  'menu-item-active': 'is-active',
  'main-content': 'tp-topbar-offset',
  'progress-indicator': 'tp-topbar__progress',
  'sidenav-menu': 'tp-topbar__menu',
  'side-nav': 'tp-sidenav',
  'side-nav-header': 'tp-sidenav__head',
  'side-nav-links': 'tp-sidenav__links',
  'side-nav-divider': 'tp-sidenav__divider',
  'side-nav-actions': 'tp-sidenav__actions',
  'caret': 'tp-navlink__caret',

  // ---- auth-card ----
  'auth-wrap': 'tp-stage',
  'auth-card': 'tp-auth tp-glass tp-glass--strong',
  'auth-heading': 'tp-auth__heading',
  'auth-subtext': 'tp-auth__subtext',
  'auth-switch-text': 'tp-auth__footnote',
  'mode-switch': 'tp-segment tp-auth__switch',
  'social-block': 'tp-auth__social',
  'social-row': 'tp-auth__social-row',
  'social-btn': 'tp-btn tp-btn--outline',
  'divider': 'tp-divider',
  'link-btn': 'tp-btn tp-btn--link',

  // ---- states: modifier → is-* ----
  'tp-card--selected': 'is-selected',
  'tp-tile--selected': 'is-selected',
  'tp-grid__row--selected': 'is-selected',
  'tp-pager__page--on': 'is-active',
  'tp-segment__item--on': 'is-active',
  'tp-check__box--on': 'is-checked',
  'tp-tag--selected': 'is-selected',
  'tp-card--disabled': 'is-disabled',
  'is-open': 'is-open',

  // ---- renamed in the tp-* layer itself ----
  'tp-selection-bar': 'tp-bar tp-bar--selection',
  'tp-aurora-bg': 'tp-aurora--mesh',
  'tp-input--textarea': 'tp-textarea',
  'tp-row--center': 'tp-row',
  'tp-panel__row--center': 'tp-panel__row--center',
};

/* names we know are legacy; flagged if they survive the pass */
const LEGACY_HINT = /^(listing-|lp-|pgn|nav-|side-nav|auth-|social-|mode-switch|link-btn|card-surface|glass|icon-circle|text-muted|visually-hidden)/;

const args = process.argv.slice(2);
const root = args[0] ?? 'src';
const write = args.includes('--write');
const extArg = args.find(a => a.startsWith('--ext='));
const EXTS = extArg ? extArg.slice(6).split(',') : ['.html', '.scss', '.css', '.ts'];

const keys = Object.keys(MAP).sort((a, b) => b.length - a.length);
const escape = s => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
// whole token only: not preceded/followed by a class-name character
const RE = new RegExp(`(?<![\\w-])(${keys.map(escape).join('|')})(?![\\w-])`, 'g');

function walk(dir, out = []) {
  for (const name of readdirSync(dir)) {
    if (name === 'node_modules' || name === '.angular' || name === 'dist' || name.startsWith('.git')) continue;
    const p = join(dir, name);
    const s = statSync(p);
    if (s.isDirectory()) walk(p, out);
    else if (EXTS.includes(extname(p))) out.push(p);
  }
  return out;
}

let filesTouched = 0, totalHits = 0;
const survivors = new Map();

for (const file of walk(root)) {
  const src = readFileSync(file, 'utf8');
  const hits = new Map();

  const next = src.replace(RE, (m) => {
    const to = MAP[m];
    hits.set(m, (hits.get(m) ?? 0) + 1);
    return to === null ? '' : to;
  });

  for (const m of src.matchAll(/class="([^"]*)"/g)) {
    for (const cls of m[1].split(/\s+/)) {
      if (cls && LEGACY_HINT.test(cls) && !MAP[cls]) survivors.set(cls, (survivors.get(cls) ?? 0) + 1);
    }
  }

  if (hits.size) {
    filesTouched++;
    const n = [...hits.values()].reduce((a, b) => a + b, 0);
    totalHits += n;
    console.log(`${file}  (${n})`);
    for (const [from, count] of [...hits].sort()) {
      console.log(`    ${from}  →  ${MAP[from] === null ? '(removed)' : MAP[from]}   ×${count}`);
    }
    if (write) writeFileSync(file, next.replace(/class="\s+"/g, 'class=""').replace(/ {2,}"/g, '"'), 'utf8');
  }
}

console.log(`\n${write ? 'Rewrote' : 'Would rewrite'} ${filesTouched} file(s), ${totalHits} replacement(s).`);
if (!write) console.log('Dry run — re-run with --write to apply.');

if (survivors.size) {
  console.log('\nUnmapped legacy-looking classes (decide by hand):');
  for (const [cls, n] of [...survivors].sort((a, b) => b[1] - a[1])) console.log(`    ${cls}  ×${n}`);
}

console.log(`
Manual follow-ups the script cannot make:
  · is-* state classes must sit ALONGSIDE the block class
    ("tp-card is-selected"), not replace it. Check every is-* it produced.
  · tp-day--edge became --start; change the range's closing day to --end.
  · matButton / matIconButton attributes → plain <button class="tp-btn …">.
  · ::ng-deep blocks left in component styles → move to tp-material.css.
`);
