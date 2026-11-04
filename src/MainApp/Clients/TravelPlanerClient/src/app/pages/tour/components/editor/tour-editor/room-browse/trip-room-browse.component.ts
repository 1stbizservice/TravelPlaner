import {
  Component,
  computed,
  effect,
  ElementRef,
  inject, Injector, inputBinding, outputBinding,
  QueryList,
  signal,
  ViewChild,
  ViewChildren
} from "@angular/core";
import {translateSignal, TranslocoDirective} from "@jsverse/transloco";
import {Room} from "../../../../cldomain/tour.model";
import {TourEditorStore} from "../../../../clapp/tour.editor.store";
import {FormControl, FormGroup, ReactiveFormsModule, Validators} from "@angular/forms";
import {DateRangeValidator} from "../../../../../../validators/StringExistAsyncValidator";
import {distinctUntilChanged, filter, map, switchMap, tap} from "rxjs";
import {isEqual} from "lodash";
import {MatDatepickerModule} from "@angular/material/datepicker";
import moment from "moment";
import {toSignal} from "@angular/core/rxjs-interop";
import {LocalDatePipe} from "../../../../../../services/date2-string";
import {ToggleData, TogglesGroup} from "../../../layouts/toggles-group/toggles-group";
import {LimitInputNumber} from "../../../layouts/directives/limit-input-number";
import {DatePicker} from "../../../layouts/date-picker/date-picker";
import {emptyRange, rangeNights, toRange} from "../../../../cldomain/contracts";
import {LimitedList} from "../../../layouts/limited-list/limited-list";
import {ListItemDirective} from "../../../layouts/directives/list-item-directive";
import {MarqueSelect} from "../../../layouts/directives/marque-select/marque-select.directive";
import {MarqueItem} from "../../../layouts/directives/marque-select/marque-item";
import {PageEvent, Paginator} from "../../../layouts/paginator/paginator";
import {RoomsPastePanel} from "./rooms-paste-panel/rooms-paste-panel";
import {Dialog} from "@angular/cdk/dialog";
import {TripRoomAssignRoom} from "./trip-room-assign-room/trip-room-assign-room";
import {createGlobalPositionStrategy} from "@angular/cdk/overlay";
import {TripBrowse} from "../trip-browse/trip-browse";
import {ConfirmDialog} from "../../../layouts/confirm-dialog/confirm-dialog";

@Component({
  selector: "app-room-browse",
  imports: [
    TranslocoDirective,
    ReactiveFormsModule,
    MatDatepickerModule,
    LocalDatePipe,
    TogglesGroup,
    LimitInputNumber,
    DatePicker,
    DatePicker,
    LimitedList,
    ListItemDirective,
    MarqueSelect,
    MarqueItem,
    Paginator,
    RoomsPastePanel,
  ],
  templateUrl: "./trip-room-browse.component.html",
  styleUrl: "./trip-room-browse.component.scss",

})
export class TripRoomBrowse {
  private editStore = inject(TourEditorStore);
  protected readonly trip = this.editStore.SelectedTrip;
  protected readonly canEditRooms = computed(()=> ['rooms','all'].includes(this.editStore.UserAccessRight()) )
  protected readonly canEditTrip = computed(()=> this.editStore.UserAccessRight() === 'all')
  protected readonly totalTrips = this.editStore.TotalTrips;
  protected readonly selectedTripSummary = this.editStore.TripSummary;
  protected readonly tourSummary = this.editStore.TourSummary;
  protected readonly unassignedMembers = this.editStore.ScopeUnassignedMembers
  protected readonly pagedRooms = this.editStore.ScopePagedRooms;
  protected readonly rooms = this.editStore.ScopeMergedRooms;
  protected readonly groupMembers = computed(()=> Object.values(this.editStore.GroupRosters()))
  protected readonly filteredRoomTotal = computed(()=> this.editStore.ScopeFilteredRooms().length)
  protected readonly roomFilter = this.editStore.RoomFilter;
  protected readonly selectedRooms = this.editStore.selectedRoomIds;
  protected readonly roomPageNumber = computed(()=> this.editStore.RoomFilter().RoomPageNumber)
  protected readonly pageAllPicked = this.editStore.scopedAllSelected;
  protected readonly tableMode = signal(false);
  protected readonly selectMode = signal(false);
  protected readonly showPastePanel = signal(false);
  protected getMember = this.editStore.retrieveMemberById;


  protected readonly dialog = inject(Dialog);
  protected readonly injector = inject(Injector)

  private readonly cardName = translateSignal('detail.rooms.view.cards', {}, {scope: 'tour'});
  private readonly tableName = translateSignal('detail.rooms.view.cards', {}, {scope: 'tour'})

  protected  RoomViewGroups = computed<ToggleData[]>(()=> {
    return [
      {key: 'cards', icon: 'grid_view', name: this.cardName(), handler: (key)=> {
          if (this.tableMode()) this.toggleViewMode() ;
        }},
      {
        key: 'table', icon: 'table_rows', name: this.tableName(), handler: (key)=> {
          if (!this.tableMode()) this.toggleViewMode();
        }
      }
    ]
  })

  protected dateFrom = signal<Date|null>(null);



  protected readonly tripForm = new FormGroup({
    location : new FormControl('', { validators: [ Validators.required, Validators.maxLength(80)]}),
    range: new FormControl(emptyRange())
  }, )


  constructor() {
    effect(() => {
      const trip = this.trip();
      if (!trip) return;
      this.tripForm.setValue({location: trip.location,  range: {
          from: trip.dateFrom,
          to: trip.dateTo
        }}, {emitEvent: false})
      this.setNightsCount();
    });
    this.tripForm.valueChanges.pipe(
        tap(value=> {
          this.setNightsCount();
          let trip = this.trip();
          if (!trip) return;
          trip = {...trip,
              location: value.location?? trip.location
              , dateFrom: value.range?.from ?? trip.dateFrom
              , dateTo: value.range?.to ?? trip.dateTo
          }
          this.editStore.updateTrip(trip)
        })
    ).subscribe();
  }

  private setNightsCount() {
    const range = this.tripForm.get('range')?.value ?? null;
    this.nightsCount.set(rangeNights(toRange(range)) ?? 0);
  }

  protected nightsCount = signal<number>(0);
  protected toggleViewMode() {this.tableMode.set(!this.tableMode());}
  protected toggleSelectMode() {
    this.selectMode.set(!this.selectMode());

  }
  protected togglePastePanel() {this.showPastePanel.set(!this.showPastePanel());}

  protected addRooms(value: number | string[] =1) {
    typeof value === 'number'
        ? Array.from({length: value}, (_,i) => this.editStore.addRoom(''))
        : value.forEach(name=> this.editStore.addRoom(name));
  }

  protected removeRoom(id: string) {
    this.editStore.removeRoom(id);
  }
  protected removeSelected() {
    this.editStore.removeSelected();
    this.editStore.clearSelection();
  }
  protected renameRoom(id: string, value: string) {
    this.editStore.updateRoom(id, value);
  }
  protected addMemberToRoom(id: string, memberId: string) {
    this.editStore.addRoomMembers(id, new Set([memberId]))
  }
  protected openAddMember() {

  }
  protected openAssignRoom(roomId: string) {
    const room = this.editStore.ScopeMergedRoomsRecord()[roomId];

    const ref = this.dialog.open(TripRoomAssignRoom, {
      injector: this.injector, ariaLabelledBy: 'assignTitle',
      width: '100%', positionStrategy: createGlobalPositionStrategy(this.injector).centerHorizontally().top('10vh'),
      bindings: [
        inputBinding('unassignedMembers', this.editStore.ScopeUnassignedMembers),
        inputBinding('assignedMembers', this.editStore.ScopeAssignedMembers),
          inputBinding('trip', this.editStore.SelectedTrip),
          inputBinding('room', ()=> room),
          outputBinding('onClose', ()=> {
            ref.close()
          }),
          outputBinding('commit', (selected: ReadonlySet<string>)=> {
            this.editStore.addRoomMembers(roomId, new Set(selected))
          })
      ],

    })
  }
  protected newTrip() {
    this.editStore.newTrip();
  }
  protected duplicateTrip() {
    this.editStore.duplicateTrip()
  }
  protected deleteTrip(id: string, title: string, subtitle : string, okLabel :string) {
    console.log('delete trip');
    const ref = this.dialog.open(ConfirmDialog, {
      bindings: [
        inputBinding('busy', this.editStore .Processing),
        inputBinding('type', ()=> 'danger'),
        inputBinding('title', ()=> title),
        inputBinding('message', ()=> subtitle),
        inputBinding('okLabel', ()=> okLabel),
        outputBinding('confirm', ()=> {
          this.editStore.deleteTrip(id).subscribe(()=> {
            ref.close()
          })
        }),
        outputBinding('cancel', ()=> {
          ref.close();
        })
      ]

    })
    // this.editorStore.deleteTrip(id);
  }

  protected onRoomQuery(value: string) {
    this.editStore.setRoomNameFilter(value);
  }


  protected togglePage() {
    this.editStore.togglePage();
  }


  protected removeMember(roomId: string, memberId: string) {
    this.editStore.removeRoomMember(roomId, [memberId])
  }

  protected toggleSelectRooms(e: {ids: ReadonlySet<string>; stateSelect: boolean}) {
    this.editStore.updateRange(e.ids, e.stateSelect);
  }

  protected setPage(e: PageEvent) {
    this.editStore.toRoomPage(e.pageIndex+1);
  }

  protected clearSelected() {
    this.editStore.clearSelection();
    this.selectMode.set(false);
  }

  protected addPastedRooms(rooms: Room[]) {
    this.editStore.upsertRooms(rooms);
  }
}

