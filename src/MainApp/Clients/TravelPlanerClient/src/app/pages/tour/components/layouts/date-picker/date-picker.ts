import { CdkTrapFocus } from '@angular/cdk/a11y';
import { hasModifierKey } from '@angular/cdk/keycodes';
import { CdkConnectedOverlay, ConnectedPosition } from '@angular/cdk/overlay';
import {
  ChangeDetectionStrategy, Component, DoCheck, ElementRef, ViewEncapsulation,
  booleanAttribute, computed, inject, input, model, signal, viewChild,
} from '@angular/core';
import { ControlValueAccessor, NgControl } from '@angular/forms';
import { TranslocoDirective } from '@jsverse/transloco';
// Your localDate pipe — point this at where it lives.
import {LocalDatePipe} from "../../../../../services/date2-string";
import {DateCalendar} from "../calendar/calendar";
import {CalendarMode, DateRangeValue, emptyRange, rangeNights, toDay, toRange} from "../../../cldomain/contracts";

let nextId = 0;

/** Trigger → panel gap in px (= --space-xs). */
const PANEL_GAP = 8;

/**
 * Field-shaped trigger + tp-calendar in a CDK connected overlay.
 *
 *   <tp-date-picker labelledBy="startLabel" formControlName="start" />
 *   <tp-date-picker mode="range" labelledBy="datesLabel" formControlName="dates" />
 *   <tp-date-picker mode="range" [range]="trip()" (rangeChange)="save($event)" />
 *
 * Works as a form control (value: Date | null, or DateRangeValue in range
 * mode) or through the date / range models — not both on one element.
 * The value only changes on Done. Escape, Cancel or a click outside closes
 * without saving.
 *
 * The panel renders at <body> level, so no ancestor's overflow, z-index or
 * stacking context (.tp-glass isolates) can clip or bury it.
 */
@Component({
  selector: 'tp-date-picker',
    imports: [TranslocoDirective, LocalDatePipe, CdkConnectedOverlay, CdkTrapFocus, DateCalendar, LocalDatePipe],
  templateUrl: './date-picker.html',
  styleUrl: './date-picker.scss',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'tp-date-picker' },
})
export class DatePicker implements ControlValueAccessor, DoCheck {
  readonly mode = input<CalendarMode>('single');
  readonly date = model<Date | null>(null);
  readonly range = model<DateRangeValue>(emptyRange());
  readonly min = input<Date | null>(null);
  readonly max = input<Date | null>(null);
  /** id of the visible field label; the trigger reads "<label> <value>". */
  readonly labelledBy = input<string | null>(null);
  /** id of a hint / error line under the field. */
  readonly describedBy = input<string | null>(null);
  /** Overrides the default "Pick a date" / "Pick dates" text. */
  readonly placeholder = input<string | null>(null);
  /** Which trigger edge the panel lines up with. */
  readonly align = input<'start' | 'end'>('end');
  /** Show "3 nights" after a range. */
  readonly showNights = input(true, { transform: booleanAttribute });
  readonly disabled = input(false, { transform: booleanAttribute });

  protected readonly open = signal(false);
  protected readonly valueId = `tp-date-picker-value-${nextId}`;
  protected readonly panelId = `tp-date-picker-panel-${nextId++}`;

  private readonly formDisabled = signal(false);
  protected readonly isDisabled = computed(() => this.disabled() || this.formDisabled());
  /** Control is invalid and touched → aria-invalid on the trigger. */
  protected readonly invalid = signal(false);

  protected readonly nights = computed(() =>
    this.mode() === 'range' && this.showNights() ? rangeNights(toRange(this.range())) : null);

  /** Below the trigger, flipping above when there's no room. */
  protected readonly positions = computed<ConnectedPosition[]>(() => {
    const x = this.align();
    return [
      { originX: x, originY: 'bottom', overlayX: x, overlayY: 'top', offsetY: PANEL_GAP },
      { originX: x, originY: 'top', overlayX: x, overlayY: 'bottom', offsetY: -PANEL_GAP },
    ];
  });

  private readonly trigger = viewChild.required<ElementRef<HTMLButtonElement>>('trigger');
  private readonly ngControl = inject(NgControl, { self: true, optional: true });
  private onChange: (value: Date | DateRangeValue | null) => void = () => {};
  private onTouched: () => void = () => {};

  constructor() {
    // Registered here rather than via NG_VALUE_ACCESSOR so we can also read
    // the control's state without a DI cycle (same pattern as MatSelect).
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngDoCheck(): void {
    const c = this.ngControl;
    this.invalid.set(!!c?.invalid && !!c?.touched);
  }

  // ControlValueAccessor -----------------------------------------------------

  writeValue(value: unknown): void {
    if (this.mode() === 'range') this.range.set(toRange(value));
    else this.date.set(toDay(value));
  }

  registerOnChange(fn: (value: Date | DateRangeValue | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(disabled: boolean): void {
    this.formDisabled.set(disabled);
    if (disabled) this.close(false);
  }

  // Panel ------------------------------------------------------------------

  protected commitDate(value: Date | null): void {
    this.date.set(value);
    this.onChange(value);
  }

  protected commitRange(value: DateRangeValue): void {
    this.range.set(value);
    this.onChange(value);
  }

  protected toggle(): void {
    if (this.open()) this.close(true);
    else if (!this.isDisabled()) this.open.set(true);
  }

  protected close(refocus: boolean): void {
    if (!this.open()) return;
    this.open.set(false);
    this.onTouched();
    if (refocus) this.trigger().nativeElement.focus();
  }

  /** Tabbing past without opening still counts as touched. */
  protected onTriggerBlur(): void {
    if (!this.open()) this.onTouched();
  }

  protected onOutsideClick(event: MouseEvent): void {
    // The trigger's own click toggles; don't close-then-reopen.
    if (!this.trigger().nativeElement.contains(event.target as Node)) this.close(false);
  }

  protected onOverlayKeydown(event: KeyboardEvent): void {
    if (event.key !== 'Escape' || hasModifierKey(event)) return;
    event.preventDefault();
    event.stopPropagation(); // a dialog listening on document stays open
    this.close(true);
  }
}
