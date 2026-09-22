import {
  ChangeDetectionStrategy,
  Component,
  computed, effect,
  input,
  output,
} from '@angular/core';
import {TranslocoDirective} from "@jsverse/transloco";

/** Shape-compatible with Angular Material's PageEvent. */
export interface PageEvent {
  pageIndex: number;
  previousPageIndex: number;
  pageSize: number;
  length: number;
}

@Component({
    selector: 'app-paginator',
    changeDetection: ChangeDetectionStrategy.OnPush,
    host: {class: 'app-paginator'},
    templateUrl: "./paginator.html",
    styleUrl: "./paginator.scss",

    imports: [
        TranslocoDirective
    ]
})
export class Paginator {
  readonly length = input(0);
  readonly pageSize = input.required<number>();
  readonly pageIndex = input(0);
  readonly pageSizeOptions = input.required<readonly number[]>();
  readonly showFirstLastButtons = input(true);
  readonly hidePageSize = input(false);
  readonly disabled = input(false);
  readonly itemName = input('Items');


  readonly page = output<PageEvent>();

  protected readonly selectId = `pgn-size-${Math.random().toString(36).slice(2, 9)}`;

  /** Always include the active size, even if the caller left it out of the options. */
  protected readonly sizeOptions = computed(() =>
      [...new Set([...this.pageSizeOptions(), this.pageSize()])].sort((a, b) => a - b),
  );

  protected readonly totalPages = computed(() =>
      Math.max(1, Math.ceil(this.length() / Math.max(1, this.pageSize()))),
  );

  protected readonly isFirst = computed(() => this.pageIndex() <= 0);
  protected readonly isLast = computed(() => this.pageIndex() >= this.totalPages() - 1);

  protected readonly rangeLabel = computed<RangeLabel>(() => {
    const total = this.length();
    if (total <= 0) return {name: 'pageNoItems', params: {start: 0, end: 0, total: 0}}
    const start = this.pageIndex() * this.pageSize() + 1;
    const end = Math.min(start + this.pageSize() - 1, total);
    let t = {start: start, end: end, total: total}
    return  {name: 'pageDescription', params: t}
  });

  protected goTo(index: number): void {
    const next = Math.min(Math.max(index, 0), this.totalPages() - 1);
    if (next === this.pageIndex()) return;
    this.emit(next, this.pageSize());
  }

  protected onSizeChange(event: Event): void {
    const size = Number((event.target as HTMLSelectElement).value);
    if (!size || size === this.pageSize()) return;

    // Keep the first visible item on screen, the way mat-paginator does.
    const firstItem = this.pageIndex() * this.pageSize();
    this.emit(Math.floor(firstItem / size), size);
  }

  private emit(pageIndex: number, pageSize: number): void {
    this.page.emit({
      pageIndex,
      previousPageIndex: this.pageIndex(),
      pageSize,
      length: this.length(),
    });
  }
}

export type RangeLabel = {name: string, params: {start: number, end: number, total: number }  }
