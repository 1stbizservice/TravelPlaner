import { Injectable, Signal, computed, linkedSignal, signal } from '@angular/core';
import moment, { Moment } from 'moment';
import {DateRangeValue, emptyRange} from "../../../cldomain/contracts";

export interface CalendarDay {
  /** 'YYYY-MM-DD' — @for track key */
  key: string;
  /** local midnight; what goes to pipes and back to the model */
  date: Date;
  /** 1–31 */
  day: number;
  inMonth: boolean;
  today: boolean;
  disabled: boolean;
}

export interface CalendarSources {
  /** Committed value. The view opens on its month and re-anchors when it changes to a month not on screen. */
  value: Signal<DateRangeValue>;
  min: Signal<Date | null>;
  max: Signal<Date | null>;
}

interface View {
  /** 1st of the month on screen */
  month: Moment;
  /** day that owns tabindex=0 — always inside `month` */
  focused: Moment;
}

const KEY = 'YYYY-MM-DD';
const startOfDay = (d: Date | null): Moment | null => (d ? moment(d).startOf('day') : null);

/**
 * Month engine for one tp-calendar (provided per component instance).
 * Owns which month is shown, which day has keyboard focus, and the
 * Monday-first grid for that month (only the weeks it touches). Moment stays inside this class;
 * everything it exposes to templates is a plain Date.
 *
 * The component hands its inputs over once with connect().
 */
@Injectable()
export class CalendarState {
  private readonly src = signal<CalendarSources>({ value: signal(emptyRange()), min: signal(null), max: signal(null) });

  private readonly min = computed(() => startOfDay(this.src().min()));
  private readonly max = computed(() => startOfDay(this.src().max()));

  private readonly view = linkedSignal<DateRangeValue, View>({
    source: () => this.src().value(),
    computation: (value, prev) => {
      // Our own commit (or an outside change) that is already visible: keep the page.
      if (prev && [value.from, value.to].some(d => d && moment(d).isSame(prev.value.month, 'month'))) return prev.value;
      const start = this.clamp(startOfDay(value.from) ?? moment().startOf('day'));
      return { month: start.clone().startOf('month'), focused: start };
    },
  });

  /** Only changes when the page turns, so focus moves don't rebuild the grid. */
  private readonly shownMonth = computed(() => this.view().month, { equal: (a, b) => a.isSame(b, 'month') });

  /** 1st of the month on screen — for the date pipe. */
  readonly month = computed(() => this.shownMonth().toDate());
  readonly focusedKey = computed(() => this.view().focused.format(KEY));

  readonly weeks = computed<CalendarDay[][]>(() => {
    const month = this.shownMonth();
    const min = this.min(), max = this.max();
    const today = moment().startOf('day');
    // Exactly the ISO weeks the month touches: 4–6 rows.
    const cursor = month.clone().startOf('isoWeek');
    const weekCount = month.clone().endOf('month').endOf('isoWeek').diff(cursor, 'weeks') + 1;
    return Array.from({ length: weekCount }, () => Array.from({ length: 7 }, () => {
      const d = cursor.clone();
      cursor.add(1, 'day');
      return {
        key: d.format(KEY),
        date: d.toDate(),
        day: d.date(),
        inMonth: d.isSame(month, 'month'),
        today: d.isSame(today, 'day'),
        disabled: (!!min && d.isBefore(min)) || (!!max && d.isAfter(max)),
      };
    }));
  });

  /** Mon…Sun of the first row — header labels go through the date pipe. */
  readonly weekdays = computed(() => this.weeks()[0].map(d => d.date));

  readonly canPrev = computed(() => {
    const min = this.min();
    return !min || this.shownMonth().isAfter(min, 'month');
  });

  readonly canNext = computed(() => {
    const max = this.max();
    return !max || this.shownMonth().isBefore(max, 'month');
  });

  connect(sources: CalendarSources): void {
    this.src.set(sources);
  }

  /** Prev / next month. The focused day travels with the page. */
  shift(months: number): void {
    this.focus(this.view().focused.clone().add(months, 'month'));
  }

  /** Move keyboard focus to a day, turning the page if it left the month. */
  focus(target: Date | Moment): void {
    const d = this.clamp(moment(target).startOf('day'));
    const { month } = this.view();
    this.view.set({ month: d.isSame(month, 'month') ? month : d.clone().startOf('month'), focused: d });
  }

  /** APG date-grid keys. Returns false for keys the grid doesn't own (Enter / Space click the day). */
  navigate(event: KeyboardEvent): boolean {
    const f = this.view().focused.clone();
    switch (event.key) {
      case 'ArrowLeft': f.subtract(1, 'day'); break;
      case 'ArrowRight': f.add(1, 'day'); break;
      case 'ArrowUp': f.subtract(1, 'week'); break;
      case 'ArrowDown': f.add(1, 'week'); break;
      case 'Home': f.startOf('isoWeek'); break;
      case 'End': f.endOf('isoWeek').startOf('day'); break;
      case 'PageUp': f.subtract(1, event.shiftKey ? 'year' : 'month'); break;
      case 'PageDown': f.add(1, event.shiftKey ? 'year' : 'month'); break;
      default: return false;
    }
    this.focus(f);
    return true;
  }

  private clamp(d: Moment): Moment {
    const min = this.min(), max = this.max();
    if (min && d.isBefore(min)) return min.clone();
    if (max && d.isAfter(max)) return max.clone();
    return d;
  }
}
