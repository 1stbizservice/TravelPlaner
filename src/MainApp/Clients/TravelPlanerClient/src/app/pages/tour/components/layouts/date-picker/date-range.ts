import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import moment from 'moment';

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
