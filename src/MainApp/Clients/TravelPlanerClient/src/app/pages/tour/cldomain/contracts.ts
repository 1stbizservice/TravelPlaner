import moment, {Moment} from "moment";
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export interface PageDto<EntityDto> {
    pageNumber: number,
    pageSize: number,
    total: number,
    payload: EntityDto[]
}
export type EntityConvert<TEntity, EntityDto> = (payloadElement: EntityDto) => TEntity



export class CalendarService {
    dates: Moment[] = [];

    get weekDates(): Moment[][] {
        return Array.from({ length: this.dates.length / 7 }, (_, i) =>
            this.dates.slice(i * 7, i * 7 + 7)
        );
    }

    constructor(readonly month: number, readonly year: number) {
        // Normalize any overflow: 13 → Feb next year, -2 → Nov previous year
        const normalized = moment([year, 0, 1]).add(month, 'months');
        this.month = normalized.month();
        this.year = normalized.year();

        const end = this.endDateOfCalendar;
        const iter = this.startDateOfCalendar;
        while (iter.isSameOrBefore(end, 'day')) {
            this.dates.push(iter.clone());
            iter.add(1, 'day');
        }
    }

    get startDateOfMonth(): Moment {
        return moment([this.year, this.month, 1]);
    }

    get endDateOfMonth(): Moment {
        return moment([this.year, this.month, 1]).endOf('month');
    }

    get startDateOfCalendar(): Moment {
        return this.startDateOfMonth.startOf('isoWeek');
    }

    get endDateOfCalendar(): Moment {
        return this.endDateOfMonth.endOf('isoWeek');
    }

    isOfMonth(date: Moment): boolean {
        return this.startDateOfMonth.isSame(date, 'month');
    }
}

export class DateRange {
    firstPickedDate: Date | null = null;
    lastPickedDate: Date | null = null;

    range: Set<Date> = new Set<Date>();



    pickDay(date: Date) {
        const picked = moment(date).startOf('day');

        // Start a new selection when: nothing picked yet, a full range already exists,
        // or the user clicked a date before the current start
        if (this.firstPickedDate === null
            || this.lastPickedDate !== null
            || picked.isBefore(this.firstPickedDate, 'day')
        ) {
            this.firstPickedDate = picked.toDate();
            this.lastPickedDate = null;
            this.range.clear();
            this.range.add(this.firstPickedDate);
            return;
        }

        // Complete the range
        this.lastPickedDate = picked.toDate();
        this.range.clear();
        for (const curr = moment(this.firstPickedDate);
             curr.isSameOrBefore(picked, 'day');
             curr.add(1, 'day')) {
            this.range.add(curr.toDate());
        }
    }

    isEdge(date: Date) {
        const d = moment(date);
        return (this.firstPickedDate !== null && d.isSame(this.firstPickedDate, 'day'))
            || (this.lastPickedDate !== null && d.isSame(this.lastPickedDate, 'day'));
    }

    isInRange(date: Date) {
        if (this.firstPickedDate === null) return false;
        const end = this.lastPickedDate ?? this.firstPickedDate;
        return moment(date).isBetween(this.firstPickedDate, end, 'day', '[]');
    }
}



export type CalendarMode = 'single' | 'range';

export interface DateRangeValue {
    from: Date | null;
    to: Date | null;
}

export const emptyRange = (): DateRangeValue => ({ from: null, to: null });

/** Local midnight, or null. Accepts Date, ISO string or epoch ms. */
export function toDay(value: unknown): Date | null {
    if (value === null || value === undefined || value === '') return null;
    const m = moment(value as moment.MomentInput);
    return m.isValid() ? m.startOf('day').toDate() : null;
}

/** Normalises anything range-shaped; an end without a start is dropped. */
export function toRange(value: unknown): DateRangeValue {
    const v = value as Partial<DateRangeValue> | null | undefined;
    const from = toDay(v?.from);
    return { from, to: from ? toDay(v?.to) : null };
}

export function rangeNights({ from, to }: DateRangeValue): number | null {
    return from && to ? moment(to).startOf('day').diff(moment(from).startOf('day'), 'days') : null;
}

/**
 * Use instead of Validators.required on a range control — required only
 * rejects null, '' and [], so { from: null, to: null } would pass.
 */
export const rangeRequired: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
    const v = control.value as DateRangeValue | null;
    return v?.from && v?.to ? null : { required: true };
};
