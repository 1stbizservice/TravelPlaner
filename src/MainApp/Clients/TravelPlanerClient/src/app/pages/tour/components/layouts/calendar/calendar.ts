import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, ViewEncapsulation,
  afterNextRender, booleanAttribute, computed, inject, input, linkedSignal, model, output,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import moment, { Moment } from 'moment';
// Your Calendar / DateRange classes — point this at wherever contracts.ts lives.
import { Calendar, DateRange } from '../../contracts';

export type CalendarMode = 'single' | 'range';

export interface DateRangeValue {
  from: Date | null;
  to: Date | null;
}

interface DayCell {
  key: string;
  date: Moment;
  label: number;
  ariaLabel: string;
  outside: boolean;
  today: boolean;
  disabled: boolean;
  /** first or last picked day — the filled circle */
  edge: boolean;
  /** band halves: start/end of a range of 2+ days; mid = strictly between */
  start: boolean;
  end: boolean;
  mid: boolean;
  /** owns tabindex=0 (roving focus) */
  focusable: boolean;
}

let nextId = 0;
const KEY_FORMAT = 'YYYY-MM-DD';

/**
 * Month calendar for one date or a date range. No Material.
 *
 *   <tp-calendar [(date)]="day" />
 *   <tp-calendar mode="range" [(range)]="trip" (applied)="close()" (cancelled)="close()" />
 *
 * With `actions` (default) picks are a draft until Done. Without it, every
 * complete pick writes straight to the model.
 *
 * Weeks start on Monday (Calendar uses isoWeek). Day/month names follow the
 * active transloco language through moment — load `moment/locale/vi` once in
 * main.ts so Vietnamese renders.
 */
@Component({
  selector: 'tp-calendar',
  standalone: true,
  imports: [TranslocoDirective],
  templateUrl: './calendar.html',
  styleUrl: './calendar.scss',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'tp-calendar',
    '[class.tp-glass]': 'glass()',
    '[class.tp-glass--chrome]': 'glass()',
    '[class.tp-glass--cool]': 'glass()',
    '[class.tp-calendar--flat]': '!glass()',
  },
})
export class DateCalendar {
  readonly mode = input<CalendarMode>('single');
  /** single mode value */
  readonly date = model<Date | null>(null);
  /** range mode value */
  readonly range = model<DateRangeValue>({ from: null, to: null });
  readonly min = input<Date | null>(null);
  readonly max = input<Date | null>(null);
  /** Cancel / Done footer. Off = commit on pick. */
  readonly actions = input(true, { transform: booleanAttribute });
  /** Frosted panel (popover). Off = flat white, for a calendar laid inline on a page. */
  readonly glass = input(true, { transform: booleanAttribute });
  /** Move focus to the selected day on first render (used by tp-date-picker). */
  readonly autofocus = input(false, { transform: booleanAttribute });

  readonly applied = output<void>();
  readonly cancelled = output<void>();

  protected readonly titleId = `tp-calendar-title-${nextId++}`;

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  private readonly transloco = inject(TranslocoService);
  private readonly lang = toSignal(this.transloco.langChanges$, { initialValue: this.transloco.getActiveLang() });

  /** Picked days not yet committed. Resets whenever the bound value changes. */
  protected readonly draft = linkedSignal(() => this.fromModel());

  /** Month on screen. Follows the bound value, not the draft, so picking doesn't jump months. */
  private readonly view = linkedSignal(() => {
    const anchor = this.anchorOf(this.fromModel());
    return { month: anchor.month(), year: anchor.year() };
  });

  /** Day that owns tabindex=0 inside the grid (roving focus). */
  private readonly focused = linkedSignal(() => this.anchorOf(this.fromModel()));

  protected readonly grid = computed(() => new Calendar(this.view().month, this.view().year));

  protected readonly monthLabel = computed(() => this.loc(this.grid().startDateOfMonth).format('MMMM YYYY'));

  protected readonly weekdays = computed(() => {
    const lang = this.lang();
    return Array.from({ length: 7 }, (_, i) => {
      const d = moment().locale(lang).isoWeekday(i + 1);
      return { short: d.format('ddd'), long: d.format('dddd') };
    });
  });

  protected readonly canPrev = computed(() => {
    const min = this.min();
    return !min || this.grid().startDateOfMonth.isAfter(min, 'month');
  });

  protected readonly canNext = computed(() => {
    const max = this.max();
    return !max || this.grid().startDateOfMonth.isBefore(max, 'month');
  });

  protected readonly weeks = computed<DayCell[][]>(() => {
    const cal = this.grid();
    const r = this.draft();
    const lang = this.lang();
    const first = r.firstPickedDate, last = r.lastPickedDate;
    const span = !!first && !!last && !moment(first).isSame(last, 'day');
    const focusKey = this.focusKeyIn(cal);
    const today = moment();
    return cal.weekDates.map(week => week.map(d => {
      const isFirst = !!first && d.isSame(first, 'day');
      const isLast = !!last && d.isSame(last, 'day');
      return {
        key: d.format(KEY_FORMAT),
        date: d,
        label: d.date(),
        ariaLabel: d.clone().locale(lang).format('dddd, LL'),
        outside: !cal.isOfMonth(d),
        today: d.isSame(today, 'day'),
        disabled: this.isDisabled(d),
        edge: r.isEdge(d.toDate()),
        start: span && isFirst,
        end: span && isLast,
        mid: span && d.isAfter(first, 'day') && d.isBefore(last, 'day'),
        focusable: d.format(KEY_FORMAT) === focusKey,
      };
    }));
  });

  /** Which end the next click sets — highlights Start or End in the header. */
  protected readonly picking = computed<'start' | 'end'>(() => {
    const r = this.draft();
    return r.firstPickedDate && !r.lastPickedDate ? 'end' : 'start';
  });

  protected readonly startLabel = computed(() => this.short(this.draft().firstPickedDate));
  protected readonly endLabel = computed(() => this.short(this.draft().lastPickedDate));
  protected readonly singleLabel = computed(() => {
    const d = this.draft().firstPickedDate;
    return d ? this.loc(moment(d)).format('dddd, LL') : null;
  });

  protected readonly nights = computed(() => {
    const { firstPickedDate: a, lastPickedDate: b } = this.draft();
    return a && b ? moment(b).diff(moment(a), 'days') : null;
  });

  protected readonly complete = computed(() => this.draft().lastPickedDate !== null);

  constructor() {
    afterNextRender(() => { if (this.autofocus()) this.focusDay(); });
  }

  protected pick(day: Moment): void {
    if (this.isDisabled(day)) return;
    const next = this.nextRange(this.draft(), day.toDate());
    this.draft.set(next);
    this.focused.set(day.clone());
    if (!this.grid().isOfMonth(day)) this.view.set({ month: day.month(), year: day.year() });
    if (!this.actions() && next.lastPickedDate) this.commit(next);
  }

  protected shiftMonth(by: number): void {
    const v = this.view();
    const m = moment([v.year, v.month, 1]).add(by, 'months');
    this.view.set({ month: m.month(), year: m.year() });
  }

  protected done(): void {
    if (!this.complete()) return;
    this.commit(this.draft());
    this.applied.emit();
  }

  protected cancel(): void {
    this.draft.set(this.fromModel());
    this.cancelled.emit();
  }

  protected onGridKey(event: KeyboardEvent): void {
    const f = this.focused().clone();
    switch (event.key) {
      case 'ArrowLeft': f.subtract(1, 'day'); break;
      case 'ArrowRight': f.add(1, 'day'); break;
      case 'ArrowUp': f.subtract(1, 'week'); break;
      case 'ArrowDown': f.add(1, 'week'); break;
      case 'Home': f.startOf('isoWeek'); break;
      case 'End': f.endOf('isoWeek').startOf('day'); break;
      case 'PageUp': f.subtract(1, event.shiftKey ? 'year' : 'month'); break;
      case 'PageDown': f.add(1, event.shiftKey ? 'year' : 'month'); break;
      default: return; // Enter / Space: the day is a real <button>, its click picks
    }
    event.preventDefault();
    const min = this.min(), max = this.max();
    if (min && f.isBefore(min, 'day')) f.set(moment(min).startOf('day').toObject());
    if (max && f.isAfter(max, 'day')) f.set(moment(max).startOf('day').toObject());
    this.focused.set(f);
    if (!this.grid().isOfMonth(f)) this.view.set({ month: f.month(), year: f.year() });
    this.focusDay();
  }

  private commit(r: DateRange): void {
    if (this.mode() === 'range') this.range.set({ from: r.firstPickedDate, to: r.lastPickedDate });
    else this.date.set(r.firstPickedDate);
  }

  /** DateRange is mutable; signals need a new instance per pick. */
  private nextRange(prev: DateRange, day: Date): DateRange {
    const r = new DateRange();
    if (this.mode() === 'single') {
      r.firstPickedDate = r.lastPickedDate = moment(day).startOf('day').toDate();
      return r;
    }
    r.firstPickedDate = prev.firstPickedDate;
    r.lastPickedDate = prev.lastPickedDate;
    r.pickDay(day);
    return r;
  }

  private fromModel(): DateRange {
    const r = new DateRange();
    const day = (d: Date | null) => (d ? moment(d).startOf('day').toDate() : null);
    if (this.mode() === 'range') {
      const { from, to } = this.range();
      r.firstPickedDate = day(from);
      r.lastPickedDate = from ? day(to) : null;
    } else {
      r.firstPickedDate = r.lastPickedDate = day(this.date());
    }
    return r;
  }

  private anchorOf(r: DateRange): Moment {
    const d = r.firstPickedDate ? moment(r.firstPickedDate) : moment().startOf('day');
    const min = this.min(), max = this.max();
    if (min && d.isBefore(min, 'day')) return moment(min).startOf('day');
    if (max && d.isAfter(max, 'day')) return moment(max).startOf('day');
    return d;
  }

  /** The focused day if it's in this month, otherwise the 1st (after prev/next). */
  private focusKeyIn(cal: Calendar): string {
    const f = this.focused();
    return (cal.isOfMonth(f) ? f : cal.startDateOfMonth).format(KEY_FORMAT);
  }

  private isDisabled(d: Moment): boolean {
    const min = this.min(), max = this.max();
    return (!!min && d.isBefore(min, 'day')) || (!!max && d.isAfter(max, 'day'));
  }

  private short(d: Date | null): string | null {
    return d ? this.loc(moment(d)).format('ll') : null;
  }

  private loc(d: Moment): Moment {
    return d.clone().locale(this.lang());
  }

  private focusDay(): void {
    afterNextRender(() => {
      this.host.nativeElement.querySelector<HTMLButtonElement>('.tp-calendar__day[tabindex="0"]')?.focus();
    }, { injector: this.injector });
  }
}
