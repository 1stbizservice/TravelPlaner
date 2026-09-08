import {
  Component,
  effect,
  ElementRef,
  forwardRef,
  inject,
  input,
  output,
  signal,
  TemplateRef,
  ViewChild
} from "@angular/core";
import {SingleFormGroupComponent} from "../../../../../services/interfaces/SingleFormGroupComponent";
import {
  FormBuilder,
  FormControl,
  FormGroup,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR,
  ReactiveFormsModule
} from "@angular/forms";
import {MatButton, MatIconButton} from "@angular/material/button";
import {
  MatExpansionPanel, MatExpansionPanelActionRow, MatExpansionPanelContent,
  MatExpansionPanelDescription,
  MatExpansionPanelHeader,
  MatExpansionPanelTitle
} from "@angular/material/expansion";
import {MatIcon} from "@angular/material/icon";
import {MatListOption, MatSelectionList} from "@angular/material/list";
import {MatFormField, MatInput, MatLabel} from "@angular/material/input";
import {MatBadge} from "@angular/material/badge";
import {TripMembersList} from "./trip-members-list/trip-members-list";
import {toSignal} from "@angular/core/rxjs-interop";
import {MatDialog, MatDialogModule, MatDialogTitle} from "@angular/material/dialog";
import {TripAddMember} from "./trip-add-member/trip-add-member";
import {MemberData, TripsService} from "../../../../../services/trips/trips-service";
import {MatToolbar} from "@angular/material/toolbar";

@Component({
  selector: "clapp-trip-room-breakdowns",
  imports: [
    ReactiveFormsModule,
    MatButton,
    MatExpansionPanel,

    MatIcon,
    MatIconButton,

    MatInput,
    MatFormField,
    MatBadge,
    TripMembersList,
    MatExpansionPanelActionRow,
    MatDialogModule,

    MatToolbar,

  ],
  templateUrl: "./trip-room-breakdowns.html",
  styleUrl: "./trip-room-breakdowns.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripRoomBreakdowns), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripRoomBreakdowns), multi: true,}
  ]
})
export class TripRoomBreakdowns extends SingleFormGroupComponent {
  public delete = output<string>()
  private readonly _tripsService = inject(TripsService);
  private readonly fb = inject(FormBuilder);
    protected override MainFG = this.fb.group({
      name: new FormControl<string>(''),
      members: new FormControl<MemberData[]>([], {nonNullable: true}),
      id: new FormControl<string>('', {nonNullable: true})
    })
  
  public CurrentMember = toSignal(this.MainFG.controls.members.valueChanges, {initialValue: []})
  
  constructor() {
    super("TripRoomBreakdowns");
    this.MainFG.controls.id.disable();
  }

  protected selectAllIntoRoom() {

  }

  protected deleteRoom() {
    this.delete.emit(this.MainFG.controls.id.value);
  }


  readonly dialog = inject(MatDialog);



  protected openPopover($event: PointerEvent) {
    const roomId = this.MainFG.controls.id.value;
    const dialogRef = this.dialog.open(TripAddMember, {
      data: {roomId: roomId, tripId: this._tripsService.GetTripId(roomId)}
    });
    dialogRef.afterClosed().subscribe((result: string) => {
      console.log(result);
      if (result !== undefined || result != '') {

        this.MainFG.controls.members.setValue([...this.MainFG.controls.members.value, {id: this._tripsService.NewId, name: result}])
      }
    });
  }
}
