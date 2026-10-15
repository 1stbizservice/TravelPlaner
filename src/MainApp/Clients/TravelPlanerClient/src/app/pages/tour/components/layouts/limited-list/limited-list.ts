import {
  afterNextRender, afterRenderEffect,
  ChangeDetectionStrategy,
  Component, computed,
  contentChild, DestroyRef,
  ElementRef,
  inject,
  input,
  signal,
  viewChildren
} from "@angular/core";
import {ListItemDirective} from "../directives/list-item-directive";
import {NgTemplateOutlet} from "@angular/common";

const EPS = 0.5; // sub-pixel tolerance


@Component({
  selector: "app-limited-list",
  imports: [
    NgTemplateOutlet
  ],
  templateUrl: "./limited-list.html",
  styleUrl: "./limited-list.scss",
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LimitedList<T extends  {id: string}> {
  readonly items = input.required<T[]>();
  readonly maxRows = input.required<number>();
  readonly ellipsisWidth = input(50);

  readonly minItemWidth = input(180);
  protected readonly itemDef = contentChild.required<ListItemDirective<T>>(ListItemDirective);
  private readonly itemEls = viewChildren<ElementRef<HTMLElement>>('item');
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;

  private readonly containerWidth = signal(0);
  private readonly gap = signal(0);

  private readonly renderBudget = computed(()=>
    LimitedList.computeRenderBudget(
        this.containerWidth(), this.gap(), this.maxRows(), this.minItemWidth()
    )
  )
  protected readonly renderedItems = computed(()=> {
    const max = this.renderBudget();
    const result =  this.items().slice(0, max);
    console.log(`limited items size; ${result.length}`);
    return result;
  })

  private readonly hasMore = computed(()=> this.renderedItems().length < this.items().length)
  protected readonly visibleCount = signal(0);
  public readonly hiddenCount = computed(() =>
      Math.max(0, this.items().length - this.visibleCount()),
  );

  constructor() {
    const destroyRef = inject(DestroyRef);
    afterNextRender(() => {
      this.readContainer();
      const ro = new ResizeObserver(() => this.readContainer());
      ro.observe(this.host);
      destroyRef.onDestroy(() => ro.disconnect());
    });

    afterRenderEffect({
      earlyRead: () => {
        const rendered = this.renderedItems();
        const els = this.itemEls();
        const width = this.containerWidth();
        const gap = this.gap();
        const maxRows = this.maxRows();
        const ellipsisWidth = this.ellipsisWidth();
        const hasMore = this.hasMore();
        if (width === 0 || els.length !== rendered.length) return null;
        const widths = els.map((e) => e.nativeElement.getBoundingClientRect().width);
        return LimitedList.computeVisibleCount(widths, width, gap, maxRows, ellipsisWidth, hasMore);
      },
      write: (count) => {
        const c = count();
        if (c !== null) this.visibleCount.set(c);
      },
    })

  }

  private readContainer(): void {
    const s = getComputedStyle(this.host);
    this.gap.set(parseFloat(s.columnGap) || 0);
    this.containerWidth.set(
        this.host.clientWidth - parseFloat(s.paddingLeft) - parseFloat(s.paddingRight),
    );
  }

  static computeRenderBudget(
      containerWidth: number,
      gap: number,
      maxRows: number,
      minItemWidth: number,
  ): number {
    if (containerWidth <= 0 || maxRows <= 0) return 0;
    const perRow = Math.max(1, Math.floor((containerWidth + gap) / (minItemWidth + gap)));
    return maxRows * perRow;
  }

  static computeVisibleCount(
      widths: readonly number[],
      containerWidth: number,
      gap: number,
      maxRows: number,
      ellipsisWidth: number,
      hasMore: boolean,
  ): number {
    if (maxRows <= 0) return 0;
    if (!hasMore && LimitedList.countThatFits(widths, containerWidth, gap, maxRows, 0) === widths.length) {
      return widths.length;
    }
    return LimitedList.countThatFits(widths, containerWidth, gap, maxRows, gap + ellipsisWidth);
  }

  static countThatFits(
      widths: readonly number[],
      containerWidth: number,
      gap: number,
      maxRows: number,
      lastRowReserve: number,
  ): number {
    let row = 1;
    let used = 0; // width used on the current row; 0 = empty row

    for (let i = 0; i < widths.length; i++) {
      const w = widths[i];
      let needed = used === 0 ? w : used + gap + w;

      // The browser wraps based on the full container width.
      if (needed > containerWidth + EPS && used > 0) {
        if (row === maxRows) return i;
        row++;
        needed = w;
      }

      // On the last allowed row, the item must also leave room for the ellipsis.
      if (row === maxRows && needed > containerWidth - lastRowReserve + EPS) return i;

      used = needed;
    }
    return widths.length;
  }

}
