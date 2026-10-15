import {Component, computed, inject} from "@angular/core";
import {RoomStore} from "../../../clapp/room.store";
import {DIALOG_DATA, DialogRef} from "@angular/cdk/dialog";
import {FormControl, FormsModule, ReactiveFormsModule} from "@angular/forms";
import {toSignal} from "@angular/core/rxjs-interop";
import {MemberRoomInfo, Room} from "../../../cldomain/tour.model";
import {normStr} from "../../../../../utils/helpers/strings";

@Component({
  selector: "app-member-assign-dialog",
  imports: [
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: "./member-assign-dialog.html",
  styleUrl: "./member-assign-dialog.scss",
})
export class MemberAssignDialog {
  protected readonly roomStore = inject(RoomStore);
  private readonly dialog = inject(DialogRef);

  protected searchControl = new FormControl('');
  private readonly search = toSignal(
      this.searchControl.valueChanges
      , {initialValue: ''}

  )

  protected readonly rooms = computed<Room[]>(() => {
        const searchValue =  this.search()?.trim() ?? '';
        const all = this.roomStore.entities();
        return searchValue !== '' ?
            all.filter(m => normStr(m.name).includes(normStr(searchValue)))
            : all.slice(0, 8);
      }
  );

  protected readonly data = inject<{id: string, name: string}>(DIALOG_DATA, { optional: true });
  protected assignFromPicker(roomId: string) {
    // this.roomStore.addRoomMembers(roomId, [this.data?.id??'']);
    this.closeRoomPicker();
  }

  protected closeRoomPicker() {
    this.dialog?.close();
  }
}
