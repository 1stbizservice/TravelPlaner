import {
  AfterViewChecked,
  ChangeDetectorRef,
  Component,
  computed,
  ElementRef,
  inject, Injector, input, inputBinding,
  OnInit, output, outputBinding,
  signal,
  ViewChild
} from "@angular/core";
import {TripStore} from "../../../../clapp/trip.store";
import { LocalDatePipe} from "../../../../../../services/date2-string";
import {TripFilterFields, TripSortCategory} from "../../../../cldomain/trip.repo";
import {ListingPage, LPFilterDef, LPSort, LPStat} from "../../../layouts/listing-page/listing-page";
import {buildFilter, Filterable, sortOptions} from "../../../../../../utils/types/type-pivoter";
import {ActivatedRoute, Router} from "@angular/router";
import {FilterValue} from "../../../../cldomain/tour.service";
import {MatDatepicker, MatDatepickerInput, MatDatepickerToggle} from "@angular/material/datepicker";
import {MatIcon} from "@angular/material/icon";
import {MatIconButton} from "@angular/material/button";
import {MatInput, MatSuffix} from "@angular/material/input";
import {Paginator, RangeLabel} from "../../../layouts/paginator/paginator";
import {FormControl, FormRecord, ReactiveFormsModule} from "@angular/forms";
import {TranslocoDirective} from "@jsverse/transloco";
import {debounceTime, distinctUntilChanged, filter, map, merge} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {NgTemplateOutlet} from "@angular/common";
import {GroupStore} from "../../../../clapp/group.store";
import {RosterStore} from "../../../../clapp/members-roster.store";
import {RoomStore} from "../../../../clapp/room.store";
import {GroupMember} from "../../../../cldomain/group.model";
import {EditableLabel} from "../../../layouts/editable-label/editable-label";
import {SidePanelDrawer} from "../../../../../../services/side-panel-drawer";
import {RoomAssignDialog} from "../../../form/room-assign-dialog/room-assign-dialog";
import {GroupFilterFields, GroupSort} from "../../../../cldomain/group.repo";
import {Card} from "../../../layouts/card/card";
import {Dialog, DialogRef} from "@angular/cdk/dialog";
import {Overlay} from "@angular/cdk/overlay";
import {MemberAssignDialog} from "../../../form/member-assign-dialog/member-assign-dialog";
import {MatDialog} from "@angular/material/dialog";
import {TripForm} from "../../../form/trip-form/trip-form";
import moment from "moment";
import {TripsLayout} from "../tour-editor";
import {Trip, TripWithAllocs} from "../../../../cldomain/tour.model";
import {EdgeFadeDirective} from "../../../layouts/directives/edge-fade.directive";
import {FocusOnSelectedDirective} from "../../../layouts/directives/focus-on-selected.directive";

@Component({
  selector: "app-trip-browse",
  imports: [

    ReactiveFormsModule,
    TranslocoDirective,
    NgTemplateOutlet,
    LocalDatePipe,
    FocusOnSelectedDirective,
    EdgeFadeDirective,

  ],
  templateUrl: "./trip-browse.html",
  styleUrl: "./trip-browse.scss",
})
export class TripBrowse  {
  public readonly trips = input.required<TripWithAllocs[]>();
  public readonly groupTotal = input.required<number>();
  public readonly selectedTripId = input<string>('');
  public readonly layout = input.required<TripsLayout>();
  public readonly isDisabled = input(false);
  public readonly filterLocation = input('')
  public readonly sortValue = input<TripSortCategory>(TripSortCategory.DateFromAsc);

  protected readonly sortOptions : SortToggleOption = {
    from: {up: TripSortCategory.DateFromAsc, down: TripSortCategory.DateFromDesc},
    to: {up: TripSortCategory.DateToAsc, down: TripSortCategory.DateToDesc},
    notIn: {up: TripSortCategory.NotAllocatedAsc, down: TripSortCategory.NotAllocatedDesc},
  }

  protected readonly selectedSort = computed(()=> {
    const value = this.sortValue();
    if (value === TripSortCategory.DateFromDesc || value === TripSortCategory.DateFromAsc)
      return 'from'
    if (value === TripSortCategory.DateToAsc || value === TripSortCategory.DateToDesc)
      return 'to'
    return 'notIn'
  })

  

  public readonly onAddTrip = output();
  public readonly onSelectTrip = output<string>();
  public readonly onChangeSort = output<TripSortCategory>();
  public readonly onChangeFilterLocation = output<string>();
  public readonly onChangeLayout = output<TripsLayout>();

  protected setLayout(layout: TripsLayout) {
    this.onChangeLayout.emit(layout);
  }
  protected setFilter(name: string) {
    this.onChangeFilterLocation.emit(name);
  }
  protected toggleSort(opt: string) {
    const option = this.sortOptions[opt];
    const value= this.selectedSort() === opt
        ? (this.sortValue() === option.up ? option.down : option.up)
            : this.sortOptions[opt].up;
    this.onChangeSort.emit(value);
  }

  protected readonly Object = Object;

  protected setSelected(id: string) {
    this.onSelectTrip.emit(id)
  }


}

export type SortToggleOption = Record<string, {up: TripSortCategory, down: TripSortCategory}>;


type Fade = {
  left: number, right: number
}

