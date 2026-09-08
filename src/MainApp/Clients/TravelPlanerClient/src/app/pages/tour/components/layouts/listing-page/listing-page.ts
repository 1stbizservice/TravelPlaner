import {Component, Input, input, output} from "@angular/core";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {TranslocoDirective} from "@jsverse/transloco";
import {FormControl, FormRecord, ReactiveFormsModule} from "@angular/forms";
import {debounceTime, distinctUntilChanged, identity, map, merge, switchMap} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {MatFormField, MatInputModule} from "@angular/material/input";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatDatepickerInput, MatDatepickerModule} from "@angular/material/datepicker";
import {MatOption, MatSelect, MatSelectModule} from "@angular/material/select";
import {MatPaginatorModule, PageEvent} from "@angular/material/paginator";
import {PageSizes} from "../../../../../utils/constants/numbers";
import {FilterValue} from "../../../cldomain/tour.service";

@Component({
  selector: "app-listing-page",
  imports: [MatButtonModule, MatIconModule, TranslocoDirective, MatFormFieldModule, ReactiveFormsModule, MatInputModule, MatDatepickerModule, MatSelectModule, MatPaginatorModule],
  templateUrl: "./listing-page.html",
  styleUrl: "./listing-page.scss",
})
export class ListingPage {
  name = input.required<string>();
  title = input.required<string>();
  subtitle = input<string>('');
  stats = input<readonly ListingPageStat[]>([]);
  filters = input<LPFilter[]>([]);
  sorts = input<readonly LPSort[]>([]);
  totalItems = input.required<number>();
  currentPage = input.required<number>();
  pageSize = input.required<number>();

  filterSortChange = output<{filters: Record<string, FilterValue>, sorts: string }>()
  addItem = output();

  toPage = output<number>();
  setPageSize = output<number>();

  protected filtersForm = new FormRecord<FormControl<FilterValue>>({});
  protected sortControl = new FormControl('');

  constructor() {
    for(const item of this.filters()) {
      this.filtersForm.addControl(item.key, new FormControl<FilterValue>(''))
    }

    merge(this.filtersForm.valueChanges, this.sortControl.valueChanges).pipe(
        debounceTime(300),
        map(()=> ({
          filters: this.filtersForm.getRawValue(), sorts: this.sortControl.getRawValue() ?? ''
        })),
        distinctUntilChanged(),
        takeUntilDestroyed(),
    ).subscribe(value => this.filterSortChange.emit(value))
  }

  protected readonly LPFilterType = LPFilterType;

  protected handlePageEvent($event: PageEvent) {
    this.setPageSize.emit($event.pageSize);
    this.toPage.emit($event.pageIndex + 1);
  }

  protected readonly PageSizes = PageSizes;
}

export interface ListingPageStat {
  name: string, value: string
}

export interface LPSort {key: string, name: string }
export enum LPFilterType {text, select, date, number}
export interface LPFilter {
  key: string, name: string, type: LPFilterType, isWide?: boolean, options?: readonly {value: string, label: string}[];
}
