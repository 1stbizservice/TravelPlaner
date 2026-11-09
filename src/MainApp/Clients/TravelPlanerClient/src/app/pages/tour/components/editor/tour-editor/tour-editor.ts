import {Component, computed, inject, inputBinding, output, outputBinding, signal} from "@angular/core";
import {RouterLink} from "@angular/router";
import {TranslocoDirective} from "@jsverse/transloco";
import {TourEditorStore} from "../../../clapp/tour.editor.store";
import {TourStatus} from "../../../cldomain/tour.model";
import {getEnumKeys} from "../../../../../utils/types/type-pivoter";
import {LocalDatePipe} from "../../../../../services/date2-string";
import {TripBrowse} from "./trip-browse/trip-browse";
import {TripRoomBrowse} from "./room-browse/trip-room-browse.component";
import {Dialog} from "@angular/cdk/dialog";
import {ConfirmDialog} from "../../layouts/confirm-dialog/confirm-dialog";

export type TripsLayout = 'side'| 'top' | 'collapse';
@Component({
  selector: "app-tour-editor",
  imports: [
    TranslocoDirective,
    RouterLink,
    LocalDatePipe,
    TripBrowse,
    TripRoomBrowse
  ],
  providers: [ TourEditorStore],

  templateUrl: "./tour-editor.html",
  styleUrl: "./tour-editor.scss",
})
export class TourEditor {
  protected readonly editorStore = inject(TourEditorStore)
  protected readonly groupTotal = computed(()=>{
    return  Object.keys(this.editorStore.GroupRosters()).length;
  })
  private readonly dialog = inject(Dialog);
  protected tripsLayout = signal<TripsLayout>('top');
  protected setTripsLayout(layout: TripsLayout) {
    this.tripsLayout.set(layout);
  }

  protected changeTourName(name: string) {
    this.editorStore.setTourName(name)
  }

  protected readonly Object = Object;
  protected readonly TourStatus = TourStatus;

  protected changeTourStatus(status: TourStatus) {
    this.editorStore.setTourStatus(status);
  }

  protected readonly getEnumKeys = getEnumKeys;
  protected readonly stop = stop;

  protected addNewTrip() {
  }


  protected selectTrip(id: string) {
    this.editorStore.selectTrip(id);
  }

  protected cancel() {

  }

  protected save() {

  }
}
