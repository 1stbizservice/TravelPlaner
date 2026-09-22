import {booleanAttribute, ChangeDetectionStrategy, Component, input, output, ViewEncapsulation} from "@angular/core";

@Component({
  selector: "article[tpCard]",
  standalone: true,
  imports: [],
  templateUrl: "./card.html",
  styleUrl: "./card.scss",
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'tp-card',
    '[class.tp-card--interactive]': 'interactive()',
    '[class.tp-card--selected]': 'selected()',
    '[class.tp-card--disabled]': 'disabled()',
    '[attr.role]': 'interactive() ? "button" : null',
    '[attr.tabindex]': 'interactive() && !disabled() ? 0 : null',
    '[attr.aria-pressed]': 'interactive() && selectable() ? selected() : null',
    '[attr.aria-disabled]': 'disabled() ? "true" : null',
    '(click)': 'activate($event)',
    '(keydown.enter)': 'activate($event)',
    '(keydown.space)': 'activate($event)',
  }

})
export class Card {
  /** Makes the card focusable, hoverable and clickable. */
  readonly interactive = input(true, { transform: booleanAttribute });
  /** Selected visual state — caller owns the value. */
  readonly selected = input(false, { transform: booleanAttribute });
  /** Blocks interaction and dims the card. */
  readonly disabled = input(false, { transform: booleanAttribute });
  /**
   * Only affects a11y semantics: true -> aria-pressed toggle (filter chips,
   * multi-select), false -> plain button (navigation).
   */
  readonly selectable = input(false, { transform: booleanAttribute });

  readonly cardClick = output<Event>();

  protected activate(event: Event): void {
    if (!this.interactive() || this.disabled()) return;
    // Space would scroll the page otherwise.
    if (event instanceof KeyboardEvent) event.preventDefault();
    this.cardClick.emit(event);
  }
}
