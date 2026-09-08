import {Component, computed, effect, inject, input, model, output} from "@angular/core";
import {MatButton} from "@angular/material/button";
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogClose,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle
} from "@angular/material/dialog";
import {MatFormField, MatInput, MatLabel, MatPrefix} from "@angular/material/input";
import {FormsModule} from "@angular/forms";
import {MemberData, TripsService} from "../../../../../../services/trips/trips-service";
import {MatIcon} from "@angular/material/icon";


export interface DialogData {
  roomId: string;
  tripId: string;
}

@Component({
  selector: "clapp-trip-add-member",
  imports: [
    MatButton,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatFormField,
    MatInput,
    MatLabel,
    MatDialogClose,
    FormsModule,
    MatIcon,
    MatPrefix
  ],
  templateUrl: "./trip-add-member.html",
  styleUrl: "./trip-add-member.scss",
})
export class TripAddMember {
  readonly data = inject<DialogData>(MAT_DIALOG_DATA);

  readonly dialogRef = inject(MatDialogRef<TripAddMember>);
  public memberName = model<string>();
  private readonly _tripsService = inject(TripsService);
  public readonly MembersList = this._tripsService.Members;
  public readonly RoomAllocs = computed(()=>{
    const alloc = this._tripsService.GetRoomAllocation(this.data.tripId);
    return alloc.map(a=> {
      return {member: a.member, room: a.room}
    });


  })


  onNoClick(): void {
    this.dialogRef.close();
  }

  protected addNewMember() {
    return this.memberName() ?? '';
  }
}


