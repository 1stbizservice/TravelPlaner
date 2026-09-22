import {Component, DestroyRef, ElementRef, inject, input, linkedSignal, output, viewChild} from "@angular/core";
import {debounceTime, Subject, take} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";

export interface NamedIdentity {
  id: string;
  name: string;

}

@Component({
  selector: "app-editable-label",
  imports: [],
  templateUrl: "./editable-label.html",
  styleUrl: "./editable-label.scss",
})
export class EditableLabel<T extends NamedIdentity> {
  readonly item = input.required<T>();
  readonly disabled = input(false);
  readonly saving = input(false);
  readonly rename = output<NamedIdentity>();
  private readonly destroyRef = inject(DestroyRef);

  private readonly field = viewChild.required<ElementRef<HTMLInputElement>>('labelField');

  readonly draft = linkedSignal<T, string>({
    source: this.item,
    computation: (item, prev) =>
        prev && prev.source.id === item.id ? prev.value : item.name,
  });

  private readonly typed = new Subject<void>();
  constructor() {
    this.typed
        .pipe(debounceTime(800), takeUntilDestroyed())
        .subscribe(() => this.commit());
  }

  onInput(e: Event): void {
    if (e instanceof InputEvent && e.isComposing) return;   // IME still composing
    this.draft.set((e.target as HTMLInputElement).value);
    this.typed.next();
  }


  protected commit() {
    const next = this.draft().trim();
    const current = this.item();
    if (!next || next === current.name) return;
    const result = new Subject<boolean>();

    this.rename.emit({ id: current.id, name: next });
  }

  protected reset(): void {
    this.draft.set(this.item().name);
  }
}
