import {Component, computed, Input, input, OnInit, output} from "@angular/core";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {TranslocoDirective} from "@jsverse/transloco";
import {FormControl, FormRecord, ReactiveFormsModule, Validators} from "@angular/forms";
import {debounceTime, distinctUntilChanged, filter, identity, map, merge, switchMap} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {MatFormField, MatInputModule} from "@angular/material/input";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatDatepickerInput, MatDatepickerModule} from "@angular/material/datepicker";
import {MatOption, MatSelect, MatSelectModule} from "@angular/material/select";
import {MatPaginatorModule, PageEvent} from "@angular/material/paginator";
import {PageSizes} from "../../../../../utils/constants/numbers";
import {FilterValue} from "../../../cldomain/tour.service";
import {FilterableFieldDef, Filterable} from "../../../../../utils/types/type-pivoter";

@Component({
  selector: "app-listing-page",
  imports: [MatButtonModule, MatIconModule, TranslocoDirective, MatFormFieldModule, ReactiveFormsModule, MatInputModule, MatDatepickerModule, MatSelectModule, MatPaginatorModule],
  templateUrl: "./listing-page.html",
  styleUrl: "./listing-page.scss",
})
export class ListingPage implements  OnInit{
  name = input.required<string>();
  title = input.required<string>();
  subtitle = input<string>('');
  stats = input<readonly LPStat[]>([]);
  filters = input<Record<string, FilterableFieldDef>>({});
  sorts = input<readonly LPSort[]>([]);
  totalItems = input.required<number>();
  currentPage = input.required<number>();
  pageSize = input.required<number>();
  i18nPrefix = input.required<string>();

  filterSortChange = output<{filters: Record<string, FilterValue>, sorts: string }>()
  addItem = output();

  toPage = output<number>();
  setPageSize = output<number>();

  protected filtersForm = new FormRecord<FormControl<FilterValue>>({});
  protected sortControl = new FormControl('');

  protected filterEntries = computed<LPFilterDef[]>(()=> Object.entries(this.filters()).map(f=>
      ({
        key: f[0], type: f[1].type, name: f[1].name, options: f[1].options ?? [], isWide: false
      })
  ))

  constructor() {

    merge(this.filtersForm.valueChanges, this.sortControl.valueChanges).pipe(
        filter(()=> this.filtersForm.valid),
        debounceTime(1000),
        map(()=> ({
          filters: this.filtersForm.getRawValue(), sorts: this.sortControl.getRawValue() ?? ''
        })),
        distinctUntilChanged(),
        takeUntilDestroyed(),
    ).subscribe(value => this.filterSortChange.emit(value))
  }

  applyFilterSort(reset: boolean) {
    if (reset) this.filtersForm.reset(undefined, {emitEvent: false});
    if (!this.filtersForm.valid) return;
    this.filterSortChange.emit({
      filters: this.filtersForm.getRawValue(), sorts: this.sortControl.getRawValue() ?? ''
    })
  }

  ngOnInit(): void {
    for(const item of Object.entries(this.filters())) {
      let key = item[0];
      let initValue = '';
      //if (item[1].type === Filterable.Enum &&  item[1].options) initValue = item[1].options[0].value.toString();
      this.filtersForm.addControl(key, new FormControl<FilterValue>(initValue, {validators:  []}));
    }
    this.sortControl.setValue(this.sorts()[0].key, {emitEvent: false});
  }

  protected readonly LPFilterType = LPFilterType;


  protected handlePageEvent($event: PageEvent) {
    console.log($event);
    this.setPageSize.emit($event.pageSize);
    this.toPage.emit($event.pageIndex + 1);
  }

  protected readonly PageSizes = PageSizes;
  protected readonly ScalarType = Filterable;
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
