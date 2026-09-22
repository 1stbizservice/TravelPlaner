import {
  AfterViewChecked,
  ChangeDetectorRef,
  Component,
  computed,
  ElementRef,
  inject, Injector, inputBinding,
  OnInit, outputBinding,
  signal,
  ViewChild
} from "@angular/core";
import {TripStore} from "../../../clapp/trip.store";
import { LocalDatePipe} from "../../../../../services/date2-string";
import {TripFilterFields, TripSortCategory} from "../../../cldomain/trip.repo";
import {ListingPage, LPFilterDef, LPSort, LPStat} from "../../layouts/listing-page/listing-page";
import {buildFilter, Filterable, sortOptions} from "../../../../../utils/types/type-pivoter";
import {ActivatedRoute, Router} from "@angular/router";
import {FilterValue} from "../../../cldomain/tour.service";
import {MatDatepicker, MatDatepickerInput, MatDatepickerToggle} from "@angular/material/datepicker";
import {MatIcon} from "@angular/material/icon";
import {MatIconButton} from "@angular/material/button";
import {MatInput, MatSuffix} from "@angular/material/input";
import {Paginator, RangeLabel} from "../../layouts/paginator/paginator";
import {FormControl, FormRecord, ReactiveFormsModule} from "@angular/forms";
import {TranslocoDirective} from "@jsverse/transloco";
import {debounceTime, distinctUntilChanged, filter, map, merge} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {NgTemplateOutlet} from "@angular/common";
import {GroupStore} from "../../../clapp/group.store";
import {RosterStore} from "../../../clapp/members-roster.store";
import {RoomStore} from "../../../clapp/room.store";
import {GroupMember} from "../../../cldomain/group.model";
import {EditableLabel} from "../../layouts/editable-label/editable-label";
import {SidePanelDrawer} from "../../../../../services/side-panel-drawer";
import {RoomAssignDialog} from "../../form/room-assign-dialog/room-assign-dialog";
import {GroupFilterFields} from "../../../cldomain/group.repo";
import {Card} from "../../layouts/card/card";
import {Dialog, DialogRef} from "@angular/cdk/dialog";
import {Overlay} from "@angular/cdk/overlay";
import {MemberAssignDialog} from "../../form/member-assign-dialog/member-assign-dialog";
import {MatDialog} from "@angular/material/dialog";
import {TripForm} from "../../form/trip-form/trip-form";
import moment from "moment";

@Component({
  selector: "app-trip-browse",
  imports: [

    ReactiveFormsModule,
    TranslocoDirective,

    EditableLabel,
    ListingPage,
    Card,
    LocalDatePipe,
  ],
  templateUrl: "./trip-browse.html",
  styleUrl: "./trip-browse.scss",
})
export class TripBrowse  {
  protected readonly tripStore = inject(TripStore);
  protected readonly rosterStore = inject(RosterStore);
  protected readonly roomStore = inject(RoomStore)

  protected readonly tripFilters = TripFilterFields;
  protected readonly tripSorts: LPSort[] = sortOptions(TripSortCategory);
  protected readonly savable = computed(()=> {
    return true;
  })

  private  readonly  dialog = inject(Dialog);
  private readonly overlay = inject(Overlay);
  private injector = inject(Injector);

  protected readonly groupMembers = computed(()=> {
    const groupId = this.tripStore.TripQueryParams()?.GroupId;
    if (!groupId) return 0;
    return this.rosterStore.Totals()[groupId];
  })

  protected readonly maxMembersPerRoom = computed(()=> {
    const roomMembers = this.roomStore.AssignedMembers();
    return Array.from({length: Math.max(
        ...roomMembers.map(m => m.members.length)
      ) + 1 },  (_, index) => index)
  })




  @ViewChild('stripTrack') stripTrack!: ElementRef<HTMLDivElement>;
  @ViewChild('unassignedChips') unassignedChipsRef?: ElementRef<HTMLElement>;
  unassignedOverflows = false;
  private cdr: ChangeDetectorRef = inject(ChangeDetectorRef);


  protected stripFade: Fade = {left: 0, right: 0};

  ngAfterViewChecked() {
    const el = this.unassignedChipsRef?.nativeElement;
    const over = !!el && el.scrollHeight > el.clientHeight + 1;
    if (over !== this.unassignedOverflows) {
      this.unassignedOverflows = over;
      this.cdr.detectChanges();
    }
  }




  protected setCriteria($event: { filters: Record<string, FilterValue>; sorts: string }) {
    if ( !this.tripStore.Sorts().includes($event.sorts))  this.tripStore.setSorts([$event.sorts]);
    this.tripStore.setFilter(
        buildFilter( TripFilterFields, $event.filters)
    )
  }


  protected openTripForm(tripId?: string) {
    if (tripId) this.tripStore.setSelectedEntityId(tripId);
    this.dialog.open(TripForm, {
      scrollStrategy: this.overlay.scrollStrategies.noop(),
      injector: this.injector,
      bindings: [
          inputBinding('mode', () =>  tripId ? 'edit': 'new' ),

      ]
    })
  }

  protected openRoomPicker(memberId: string, name: string) {
    if (this.roomStore.entities().length === 0) return;
    this.dialog.open(MemberAssignDialog, {
      scrollStrategy: this.overlay.scrollStrategies.noop(),
      injector: this.injector,
      data: {id: memberId, name:name }
    });
  }

  protected openAddMembers(roomId: string, $event: PointerEvent, ) {
    this.roomStore.setSelectedEntityId(roomId);
    this.dialog.open(RoomAssignDialog, {
      injector: this.injector,
      scrollStrategy: this.overlay.scrollStrategies.noop(),
      // panelClass: ['tp-drawer', `tp-drawer--${side}`],
      // backdropClass: 'tp-drawer-backdrop',
      restoreFocus: true,
    })
  }

  protected save() {

  }

  protected reload() {

  }

  private read(el?: HTMLElement) {
    if (!el) return { left: 0, right: 0 };
    const max = el.scrollWidth - el.clientWidth;
    return { left: el.scrollLeft > 4 ? 1 : 0, right: max > 4 && el.scrollLeft < max - 4 ? 1 : 0 };
  }
  measureFades() {
    this.stripFade = this.read(this.stripTrack?.nativeElement);
  }


  protected readonly ScalarType = Filterable;
  protected view: string = 'cards';



  protected newTrip() {

    this.openTripForm();
  }
}

type Fade = {
  left: number, right: number
}
