import {afterEveryRender, booleanAttribute, Directive, ElementRef, inject, input} from "@angular/core";

@Directive({
  selector: "[tpFocusOnSelectedDirective]",
  host: { '[class.is-selected]': 'selected()' }, // optional: the directive sets the class too

})
export class FocusOnSelectedDirective {
  readonly selected = input(false, { alias: 'tpFocusOnSelectedDirective', transform: booleanAttribute });
  private readonly el = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private wasSelected = false;
  private lastIndex = -1;
  constructor() {
    // make non-focusable elements (article, li, div) focusable from code
    if (!this.el.hasAttribute('tabindex')) this.el.tabIndex = -1;

    afterEveryRender(() => {
      if (!this.selected()) {
        this.wasSelected = false;
        this.lastIndex = -1;
        return; // unselected items do nothing: cheap
      }

      const index = this.indexInParent();
      const becameSelected = !this.wasSelected;
      const moved = index !== this.lastIndex; // sort or filter changed my position

      this.wasSelected = true;
      this.lastIndex = index;

      if (becameSelected || moved) this.reveal();
    });
  }

  private indexInParent(): number {
    const parent = this.el.parentElement;
    return parent ? Array.prototype.indexOf.call(parent.children, this.el) : -1;
  }

  private reveal(): void {
    const active = document.activeElement;
    const userIsTyping = active instanceof HTMLInputElement || active instanceof HTMLTextAreaElement;

    if (!userIsTyping) this.el.focus({ preventScroll: true });
    this.el.scrollIntoView({ block: 'nearest', behavior: 'smooth' });
  }

}
