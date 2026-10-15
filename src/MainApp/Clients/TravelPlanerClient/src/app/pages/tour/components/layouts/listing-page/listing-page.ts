import {
  Component,
  computed,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  Input,
  input,
  OnInit,
  output,
  ViewChild
} from "@angular/core";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {TranslocoDirective} from "@jsverse/transloco";
import {FormControl, FormRecord, ReactiveFormsModule, Validators} from "@angular/forms";
import {debounceTime, distinctUntilChanged, filter, identity, map, merge, skip, startWith, switchMap} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {MatFormField, MatInputModule} from "@angular/material/input";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatDatepickerInput, MatDatepickerModule} from "@angular/material/datepicker";
import {MatOption, MatSelect, MatSelectModule} from "@angular/material/select";
import {MatPaginatorModule, PageEvent} from "@angular/material/paginator";
import {PageSizes} from "../../../../../utils/constants/numbers";
import {FilterValue} from "../../../cldomain/tour.service";
import {FilterableFieldDef, Filterable} from "../../../../../utils/types/type-pivoter";
import {Paginator, RangeLabel} from "../paginator/paginator";
import {CalculateTotalPages} from "../../../../../utils/helpers/pages";
import {DialogRef} from "@angular/cdk/dialog";
import {readonly} from "@angular/forms/signals";
import {LocalDatePipe} from "../../../../../services/date2-string";

@Component({
  selector: "app-listing-page",
  imports: [MatButtonModule, MatIconModule, TranslocoDirective, MatFormFieldModule, ReactiveFormsModule, MatInputModule, MatDatepickerModule, MatSelectModule, MatPaginatorModule, Paginator],
  templateUrl: "./listing-page.html",
  providers: [LocalDatePipe],
  styleUrl: "./listing-page.scss",
})
export class ListingPage<TStatData extends { [p: string]: any}> implements  OnInit{
  name = input.required<string>();
  title = input.required<string>();
  subtitle = input<string>('');

  statData = input<TStatData | null>();

  filters = input<Record<string, FilterableFieldDef>>({});
  sorts = input<readonly LPSort[]>([]);
  totalItems = input.required<number>();
  currentPage = input.required<number>();
  pageSize = input.required<number>();
  i18nPrefix = input.required<string>();
  paginatorOnFilter = input<boolean>(false);

  filterSortChange = output<{filters: Record<string, FilterValue>, sorts: string }>()
  addItem = output();
  toPage = output<number>();
  setPageSize = output<number>();

  private readonly localDate = inject(LocalDatePipe);
  private readonly dialogRef = inject(DialogRef, {optional: true});
  private readonly host: {close(): void} | null = this.dialogRef ?? null;
  protected readonly dismissible = this.host !== null;
  protected closeDialog() {
    this.host?.close();
  }

  protected filtersForm = new FormRecord<FormControl<FilterValue>>({});
  protected sortControl = new FormControl('');
  protected readonly totalPages = computed(()=> CalculateTotalPages(this.pageSize(), this.totalItems()))

  protected filterEntries = computed<LPFilterDef[]>(()=> Object.entries(this.filters()).map(f=>
      ({
        key: f[0], type: f[1].type, name: f[1].name, options: f[1].options ?? [], isWide: false
      })
  ))
  protected stats = computed<LPStat[]>(()=> {
    const statData = this.statData();
    if (!statData) return [];

    return Object.keys(statData).map(s=> ({name: s, value:
          (statData[s] instanceof Date && !isNaN(statData[s].getDate()) ) ? this.localDate.transform(statData[s]) : statData[s]
    }))
  })
  private destroyRef = inject(DestroyRef);

  ngOnInit(): void {
    for (const key of Object.keys(this.filters())) {
      this.filtersForm.addControl(
          key,
          new FormControl<FilterValue>(''),
          { emitEvent: false }            // ← no valueChanges during setup
      );
    }
    this.sortControl.setValue(this.sorts()[0].key, { emitEvent: false });

    // subscribe AFTER controls exist, so init can never trigger it
    const initial = this.currentFilterSort();

    merge(this.filtersForm.valueChanges, this.sortControl.valueChanges).pipe(
        filter(() => this.filtersForm.valid),
        debounceTime(300),
        map(() => this.currentFilterSort()),
        startWith(initial),                                   // seed the comparison
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        skip(1),                                              // don't emit the seed
        takeUntilDestroyed(this.destroyRef),                  // needed outside constructor
    ).subscribe(value => this.filterSortChange.emit(value));
  }

  private currentFilterSort() {
    return {
      filters: this.filtersForm.getRawValue(),
      sorts: this.sortControl.getRawValue() ?? '',
    };
  }


  applyFilterSort(reset: boolean) {
    if (reset) this.filtersForm.reset(undefined, {emitEvent: false});
    if (!this.filtersForm.valid) return;
    this.filterSortChange.emit({
      filters: this.filtersForm.getRawValue(), sorts: this.sortControl.getRawValue() ?? ''
    })
  }



  protected readonly LPFilterType = LPFilterType;


  protected handlePageEvent($event: PageEvent) {
    console.log($event);
    this.setPageSize.emit($event.pageSize);
    this.toPage.emit($event.pageIndex + 1);
  }

  protected readonly PageSizes = PageSizes;
  protected readonly ScalarType = Filterable;

  //display
  @ViewChild('fieldsTrack') fieldsTrack!: ElementRef<HTMLDivElement>;
  protected fieldsFade: Fade = {left: 0, right: 0}

  private read(el?: HTMLElement) {
    if (!el) return { left: 0, right: 0 };
    const max = el.scrollWidth - el.clientWidth;
    return { left: el.scrollLeft > 4 ? 1 : 0, right: max > 4 && el.scrollLeft < max - 4 ? 1 : 0 };
  }
  measureFades() {
    // this.stripFade = this.read(this.stripTrack?.nativeElement);
    this.fieldsFade = this.read(this.fieldsTrack?.nativeElement);
  }

  protected readonly rangeLabel = computed<RangeLabel>(() => {
    const total = this.totalPages();
    if (total <= 0) return {name: 'pageNoItems', params: {start: 0, end: 0, total: 0, itemName: this.name()}}
    const start = this.currentPage() * this.pageSize() + 1;
    const end = Math.min(start +  this.pageSize() - 1, total);
    let t = {start: start, end: end, total: total, itemName: this.name()}
    return  {name: 'pageDescription', params: t}
  });


}

export interface LPStat {
  name: string, value: string
}

export interface LPSort {key: string, name: string }
export enum LPFilterType {text, select, date, number}
export type LPFilterDef = {key: string, type: Filterable, name: string, isWide: boolean, options: readonly { value: string | number; name: string }[]};

// {
//   key: string, name: string, type: LPFilterType, isWide?: boolean, options?: readonly {value: string, label: string}[];
// }


type Fade = {
  left: number, right: number
}
