import {Directive, signal} from "@angular/core";

@Directive({
  selector: "[appToggleDirective]",
  exportAs: 'appToggle'
})
export class ToggleDirective {
  public readonly on = signal(false);
  public toggle() {
    this.on.set(!this.on());
  }
}
