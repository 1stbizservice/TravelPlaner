import {Directive, signal} from "@angular/core";

@Directive({
  selector: "[appToggleDirective]",
  exportAs: 'appToggle'
})
export class ToggleDirective {
  private readonly _on = signal(false);
  public readonly on = this._on.asReadonly();
  public toggle() {
    this._on.set(!this.on());
  }
}
