import {
  afterNextRender, booleanAttribute, ChangeDetectionStrategy, Component, computed,
  effect, ElementRef, Injector, input, output, viewChild, ViewEncapsulation, inject,
} from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';

export type ConfirmDialogType = 'warning' | 'danger' | 'info';

const GLYPH: Record<ConfirmDialogType, string> = {
  warning: 'warning',
  danger: 'report',
  info: 'info',
};

let nextId = 0;

/**
 * Two-button confirm dialog (OK / Cancel) in three tones.
 *
 *   <tp-confirm-dialog
 *     [open]="deleting() !== null" type="danger" icon="delete"
 *     [title]="t('trip.delete.title', { name: deleting()?.name })"
 *     [message]="t('trip.delete.message', { count: deleting()?.people })"
 *     [okLabel]="t('trip.delete.ok')" [busy]="saving()"
 *     (confirm)="deleteTrip()" (cancel)="deleting.set(null)" />
 *
 * Callers pass already-translated title/message/labels. OK and Cancel fall
 * back to confirm.ok / confirm.cancel.
 *
 * OK button per type: warning -> tp-btn--primary (orange), danger ->
 * tp-btn--danger, info -> tp-btn--filled (blue). Danger opens with focus on
 * Cancel so Enter never destroys anything; the others focus OK.
 */
@Component({
  selector: 'tp-confirm-dialog',
  standalone: true,
  imports: [TranslocoDirective],
  templateUrl: './confirm-dialog.html',
  styleUrl: './confirm-dialog.scss',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class ConfirmDialog {
  readonly open = input(false, { transform: booleanAttribute });
  readonly type = input<ConfirmDialogType>('info');
  readonly title = input.required<string>();
  readonly message = input<string>('');
  readonly okLabel = input<string>('');
  readonly cancelLabel = input<string>('');
  /** Material Icons ligature; defaults per type. */
  readonly icon = input<string>('');
  /** OK is in flight: both buttons lock and Escape / scrim clicks are ignored. */
  readonly busy = input(false, { transform: booleanAttribute });
  /** Scrim click cancels. Off for dialogs that must be answered. */
  readonly dismissible = input(true, { transform: booleanAttribute });

  readonly confirm = output<void>();
  readonly cancel = output<void>();

  protected readonly glyph = computed(() => this.icon() || GLYPH[this.type()]);
  protected readonly titleId = `tp-confirm-title-${++nextId}`;
  protected readonly messageId = `tp-confirm-msg-${nextId}`;

  private readonly okBtn = viewChild<ElementRef<HTMLButtonElement>>('okBtn');
  private readonly cancelBtn = viewChild<ElementRef<HTMLButtonElement>>('cancelBtn');
  private readonly injector = inject(Injector);
  private returnFocus: HTMLElement | null = null;

  constructor() {
    effect(() => {
      if (this.open()) {
        this.returnFocus = document.activeElement as HTMLElement | null;
        afterNextRender(() => {
          const target = this.type() === 'danger' ? this.cancelBtn() : this.okBtn();
          target?.nativeElement.focus();
        }, { injector: this.injector });
      } else if (this.returnFocus) {
        this.returnFocus.focus?.();
        this.returnFocus = null;
      }
    });
  }

  protected onOk(): void {
    if (!this.busy()) this.confirm.emit();
  }

  protected onCancel(): void {
    if (!this.busy()) this.cancel.emit();
  }

  protected onEscape(): void {
    if (this.open()) this.onCancel();
  }

  protected onScrim(event: MouseEvent): void {
    if (this.dismissible() && event.target === event.currentTarget) this.onCancel();
  }

  /** Two buttons, so the focus trap is just a wrap-around. */
  protected trapTab(event: Event): void {
    const e = event as KeyboardEvent;
    const first = this.cancelBtn()?.nativeElement;
    const last = this.okBtn()?.nativeElement;
    if (!first || !last) return;
    if (e.shiftKey && document.activeElement === first) { last.focus(); e.preventDefault(); }
    else if (!e.shiftKey && document.activeElement === last) { first.focus(); e.preventDefault(); }
  }
}
