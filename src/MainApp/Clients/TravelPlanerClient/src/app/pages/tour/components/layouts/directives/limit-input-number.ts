import {Directive, ElementRef, inject} from "@angular/core";
import {NgControl} from "@angular/forms";

@Directive({
  selector: 'input[type=number][appNumberLimit]',
  standalone: true,
  host: {
    '(keydown)': 'onKeydown($event)',
    '(input)': 'onInput()',
    '(blur)': 'onBlur()',
  },
})
export class LimitInputNumber {
  private el = inject<ElementRef<HTMLInputElement>>(ElementRef).nativeElement;
  private ngControl = inject(NgControl, { optional: true, self: true });

  private get min(): number | null {
    return this.el.min === '' ? null : Number(this.el.min);
  }
  private get max(): number | null {
    return this.el.max === '' ? null : Number(this.el.max);
  }

  // Block characters that type="number" allows but you probably don't want
  onKeydown(e: KeyboardEvent) {
    if (e.key === 'e' || e.key === 'E' || e.key === '+') e.preventDefault();
    if (e.key === '-' && this.min !== null && this.min >= 0) e.preventDefault();
  }

  // While typing: only clamp the MAX (clamping min here would break typing "15" when min=10)
  onInput() {
    const n = this.el.valueAsNumber;       // NaN when empty or incomplete like "-"
    if (Number.isNaN(n)) return;
    if (this.max !== null && n > this.max) this.write(this.max);
  }

  // When leaving the field: now it's safe to enforce the MIN
  onBlur() {
    const n = this.el.valueAsNumber;
    if (Number.isNaN(n)) return;
    if (this.min !== null && n < this.min) this.write(this.min);
    else if (this.max !== null && n > this.max) this.write(this.max);
  }

  private write(value: number) {
    this.el.value = String(value);
    this.ngControl?.control?.setValue(value);  // keep ngModel / FormControl in sync
  }
}
