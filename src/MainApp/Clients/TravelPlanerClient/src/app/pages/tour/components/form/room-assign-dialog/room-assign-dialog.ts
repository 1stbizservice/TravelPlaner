import {Component, computed, inject, signal} from "@angular/core";
import {RoomStore} from "../../../clapp/room.store";
import {RosterStore} from "../../../clapp/members-roster.store";
import {ListingPage} from "../../layouts/listing-page/listing-page";
import {TranslocoDirective} from "@jsverse/transloco";
import {TripStore} from "../../../clapp/trip.store";
import {FormControl, ReactiveFormsModule} from "@angular/forms";
import {catchError, debounce, debounceTime, map, of, tap} from "rxjs";
import {MemberRoomInfo} from "../../../cldomain/tour.model";
import {toSignal} from "@angular/core/rxjs-interop";
import {DialogRef} from "@angular/cdk/dialog";

@Component({
  selector: "app-room-assign-dialog",
  imports: [

    ReactiveFormsModule
  ],
  templateUrl: "./room-assign-dialog.html",
  styleUrl: "./room-assign-dialog.scss",
})
export class RoomAssignDialog {
  protected readonly roomStore = inject(RoomStore);
  protected readonly selectedMemberIds = new Set<string>();

  private readonly dialogRef = inject(DialogRef, {optional: true});



  protected searchControl = new FormControl('');

  private readonly search = toSignal(
      this.searchControl.valueChanges
      , {initialValue: ''}

  )
  //
  // protected readonly assignments = computed<MemberRoomInfo[]>(() => {
  //       const searchValue =  this.search()?.trim() ?? '';
  //       // const all = this.roomStore.MemberAssignments();
  //       // const result =  searchValue !== '' ?
  //       //     all.filter(m=> m.name.includes(searchValue))
  //       //     : all.filter(m=> m.roomId === '').slice(0,8);
  //       // const filteredIds = result.map(r=>r.id);
  //       // const selectedIds =  Array.from(this.selectedMemberIds);
  //       // selectedIds.forEach(id => {
  //       //   if (!filteredIds.includes(id)) this.selectedMemberIds.delete(id);
  //       // })
  //       // return result;
  //     }
  // );



  protected closeAddMembers() {
    const roomId = this.roomStore.selectedEntityId()?.toString();
    // if (roomId && this.selectedMemberIds.size !== 0) {
    //   this.roomStore.addRoomMembers(roomId,[... this.selectedMemberIds] )
    // }
    this.dialogRef?.close();

  }

  protected reAssign(id: string, currentRoomId: string) {
    const roomId = this.roomStore.selectedEntityId()?.toString();
    // if (roomId) {
    //   this.roomStore.removeRoomMember(currentRoomId, id);
    //   this.roomStore.addRoomMembers(roomId, [id]);
    // }
  }

  protected fillRoom() {
    const roomId = this.roomStore.selectedEntityId()?.toString();
    // const notAssigned = this.roomStore.UnassignedMembers().members.map(m=>m.id);
    // if (roomId && notAssigned.length <= this.roomStore.MaxRoomSize()) {
    //   this.roomStore.addRoomMembers(roomId, notAssigned);
    // }
  }

  protected selectMember(id: string, e: Event) {
    const isSelected = (e.target as HTMLInputElement).checked;
    if (isSelected) this.selectedMemberIds.add(id);
    else this.selectedMemberIds.delete(id);
  }

  protected readonly console = console;
}

