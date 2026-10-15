import {Component, computed, input, model, output, signal} from "@angular/core";
import {GroupMember} from "../../../../../cldomain/group.model";
import {normStr} from "../../../../../../../utils/helpers/strings";
import {TranslocoDirective} from "@jsverse/transloco";
import {CdkTrapFocus} from "@angular/cdk/a11y";
import {Room, RoomMember, Trip} from "../../../../../cldomain/tour.model";
import {FormsModule} from "@angular/forms";
import {MarqueSelect} from "../../../../layouts/directives/marque-select/marque-select.directive";
import {MarqueItem} from "../../../../layouts/directives/marque-select/marque-item";
import {sign} from "node:crypto";

@Component({
  selector: "app-trip-room-assign-room",
  imports: [
    TranslocoDirective,
    FormsModule,
    MarqueSelect,
    MarqueItem
  ],
  templateUrl: "./trip-room-assign-room.html",
  styleUrl: "./trip-room-assign-room.scss",
})
export class TripRoomAssignRoom {
  public unassignedMembers = input.required<RoomMember[]>();
  public assignedMembers = input.required<RoomMember[]>();
  protected nameQuery = signal<string>('');
  public trip = input.required<Trip>();
  public room = input.required<Room>();
  browseType = signal<'unassigned' | 'assigned'>('unassigned');
  onClose = output();
  commit = output<Set<string>>();
  protected limit = 20;
  protected selected = signal<Set<string>>(new Set());



  protected membersList = computed<RoomMember[]>(()=> {
    return (this.browseType() === 'assigned' ? this.assignedMembers() :  this.unassignedMembers())
        .filter(m=> normStr(m.name).toLowerCase().includes(normStr(this.nameQuery()).toLowerCase()))
  })


  protected close() {
    this.onClose.emit()
  }

  protected onQuery(value: string) {
      if (value) this.nameQuery.set(value);
  }

  protected setSource(source: 'unassigned' | 'assigned') {
    this.browseType.set(source);
  }

  protected onSelect(e: {ids: ReadonlySet<string>; stateSelect: boolean}) {
      const newSelected = e.stateSelect ?  this.selected().union(e.ids) : this.selected().difference(e.ids);
      this.selected.set(newSelected);
  }

  protected submit() {
    this.commit.emit(this.selected());
    this.close()
  }
}
