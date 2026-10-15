import {DestroyRef, Directive, ElementRef, inject, input} from "@angular/core";
import {MarqueSelect} from "./marque-select.directive";

@Directive({
  selector: "[appMarqueItem]",
  exportAs: 'marqueItem',
  host: {
    '(pointerdown)': 'parent.onDown($event, this.id())',
    '[class.marque-selected]': 'isChecked()',
    '[attr.aria-selected]': 'isChecked()'
  },

})
export class MarqueItem {
  readonly id      = input.required<string>({ alias: 'appMarqueItem' });
  readonly element = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  readonly parent  = inject(MarqueSelect);
  private readonly destroyRef = inject(DestroyRef);


  constructor() {
    this.parent.registerItem(this);
    this.destroyRef.onDestroy(()=> {
      this.parent.unregisterItem(this);
    })
  }

  isChecked() {
    return this.parent.isChecked(this.id())
  }


}
