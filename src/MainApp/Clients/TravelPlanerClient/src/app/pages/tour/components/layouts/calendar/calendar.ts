import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, ViewEncapsulation,
  afterNextRender, booleanAttribute, computed, inject, input, linkedSignal, model, output,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { CalendarDay, CalendarState } from './calendar.state';
import {LocalDatePipe} from "../../../../../services/date2-string";
import {CalendarMode, DateRangeValue, emptyRange, rangeNights, toDay, toRange} from "../../../cldomain/contracts";

interface DayCell extends CalendarDay {
  /** first or last picked day — the filled circle */
  edge: boolean;
  /** band halves of a 2+ day range; mid = strictly between */
  start: boolean;
  end: boolean;
  mid: boolean;
  /** owns tabindex=0 (roving focus) */
  focusable: boolean;
}

let nextId = 0;

/**
 * Month calendar for one date or a date range.
 *
 *   <tp-calendar [(date)]="day" />
 *   <tp-calendar mode="range" [(range)]="trip" (applied)="close()" (cancelled)="close()" />
 *
 * With `actions` (default) picks are a draft until Done; without it every
 * complete pick writes straight to the model. Month generation, paging and
 * keyboard focus live in CalendarState (one instance per calendar).
 *
 * Full dates go through localDate; month title and weekday labels use the
 * built-in date pipe with the active transloco language.
 */
@Component({
  selector: 'tp-calendar',
  imports: [TranslocoDirective, DatePipe, LocalDatePipe],
  templateUrl: './calendar.html',
  styleUrl: './calendar.scss',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [CalendarState],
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
  readonly date = model<Date | null>(null);
  readonly range = model<DateRangeValue>(emptyRange());
  readonly min = input<Date | null>(null);
  readonly max = input<Date | null>(null);
  /** Cancel / Done footer. Off = commit on pick. */
  readonly actions = input(true, { transform: booleanAttribute });
  /** Frosted panel. Off = flat white, for a calendar laid inline on a page. */
  readonly glass = input(true, { transform: booleanAttribute });
  /** Focus the selected day after first render (tp-date-picker sets this). */
  readonly focusOnInit = input(false, { transform: booleanAttribute });

  readonly applied = output<void>();
  readonly cancelled = output<void>();

  protected readonly cal = inject(CalendarState);
  protected readonly titleId = `tp-calendar-title-${nextId++}`;

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  private readonly transloco = inject(TranslocoService);
  /** Locale for the date pipe. 'vi' needs registerLocaleData — see README. */
  protected readonly locale = toSignal(this.transloco.langChanges$, { initialValue: this.transloco.getActiveLang() });

  /** Bound value as a range ({ d, d } in single mode), days at local midnight. */
  private readonly value = computed<DateRangeValue>(() => {
    if (this.mode() === 'range') return toRange(this.range());
    const d = toDay(this.date());
    return { from: d, to: d };
  });

  /** Picks not yet committed. Re-seeds whenever the bound value changes. */
  protected readonly draft = linkedSignal(() => this.value());

  protected readonly weeks = computed<DayCell[][]>(() => {
    const { from, to } = this.draft();
    const a = from?.getTime() ?? NaN;
    const b = to?.getTime() ?? NaN;
    const span = a < b; // false while either end is missing (NaN) or for a same-day pick
    const focusKey = this.cal.focusedKey();
    return this.cal.weeks().map(week => week.map(d => {
      const t = d.date.getTime();
      return {
        ...d,
        edge: t === a || t === b,
        start: span && t === a,
        end: span && t === b,
        mid: span && t > a && t < b,
        focusable: d.key === focusKey,
      };
    }));
  });

  /** Which end the next click sets — highlights Start or End in the header. */
  protected readonly picking = computed<'start' | 'end'>(() => {
    const { from, to } = this.draft();
    return from && !to ? 'end' : 'start';
  });

  protected readonly nights = computed(() => rangeNights(this.draft()));
  protected readonly complete = computed(() => this.draft().to !== null);

  constructor() {
    this.cal.connect({ value: this.value, min: this.min, max: this.max });
    afterNextRender(() => { if (this.focusOnInit()) this.focusGrid(); });
  }

  protected pick(cell: DayCell): void {
    if (cell.disabled) return;
    const next = this.mode() === 'range' ? extend(this.draft(), cell.date) : { from: cell.date, to: cell.date };
    this.draft.set(next);
    this.cal.focus(cell.date);
    if (!this.actions() && next.to) this.commit(next);
  }

  protected onGridKey(event: KeyboardEvent): void {
    if (!this.cal.navigate(event)) return;
    event.preventDefault();
    this.focusGrid();
  }

  protected done(): void {
    if (!this.complete()) return;
    this.commit(this.draft());
    this.applied.emit();
  }

  protected cancel(): void {
    this.draft.set(this.value());
    this.cancelled.emit();
  }

  private commit({ from, to }: DateRangeValue): void {
    if (this.mode() === 'range') this.range.set({ from, to });
    else this.date.set(from);
  }

  private focusGrid(): void {
    afterNextRender(() => {
      this.host.nativeElement
        .querySelector<HTMLButtonElement>('.tp-calendar__day[tabindex="0"]')
        ?.focus({ preventScroll: true });
    }, { injector: this.injector });
  }
}

/** First click starts; second ends. A click before the start, or after a finished range, starts over. */
function extend({ from, to }: DateRangeValue, day: Date): DateRangeValue {
  if (!from || to || day.getTime() < from.getTime()) return { from: day, to: null };
  return { from, to: day };
}
