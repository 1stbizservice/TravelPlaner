import {Directive, inject, input, TemplateRef} from "@angular/core";

@Directive({
  selector: "ng-template[appListItemDirective]",
})
export class ListItemDirective<T> {
  readonly tpListItemOf = input<readonly T[]>();
  readonly template = inject<TemplateRef<ListItemContext<T>>>(TemplateRef);

  static ngTemplateContextGuard<T>(
      _dir: ListItemDirective<T>,
      ctx: unknown,
  ): ctx is ListItemContext<T> {
    return true;
  }

}



export interface ListItemContext<T> {
  $implicit: T;
  index: number;
}
