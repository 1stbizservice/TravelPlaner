import {
  afterNextRender, booleanAttribute, ChangeDetectionStrategy, Component, computed,
  effect, ElementRef, Injector, input, output, viewChild, ViewEncapsulation, inject, Input,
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

})
export class ConfirmDialog {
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

  readonly confirm = output<void>();
  readonly cancel = output<void>();

  protected readonly glyph = computed(() => this.icon() || GLYPH[this.type()]);
  protected readonly titleId = `tp-confirm-title-${++nextId}`;
  protected readonly messageId = `tp-confirm-msg-${nextId}`;


  constructor() {

  }

  protected onOk(): void {
    if (!this.busy()) this.confirm.emit();
  }

  protected onCancel(): void {
    if (!this.busy()) this.cancel.emit();
  }

}
