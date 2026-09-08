import {Component, inject} from "@angular/core";
import {ListingPage} from "../layouts/listing-page/listing-page";
import {GroupStore} from "../../clapp/group.store";
import {TranslocoDirective} from "@jsverse/transloco";
import {filterDate, filterStr, FilterValue} from "../../cldomain/tour.service";
import {MatCardModule} from "@angular/material/card";

@Component({
  selector: "app-group-browse",
  imports: [
    ListingPage,
    TranslocoDirective, MatCardModule
  ],
  templateUrl: "./group-browse.html",
  styleUrl: "./group-browse.scss",
})
export class GroupBrowse {
  protected readonly GroupStore = inject(GroupStore);


  protected setCriteria($event: { filters: Record<string, FilterValue>; sorts: string }) {
    if ( !this.GroupStore.Sorts().includes($event.sorts))  this.GroupStore.setSorts([$event.sorts]);
    this.GroupStore.setFilter({
      Name: filterStr($event.filters['Name']),
      CreatedAtFrom: filterDate($event.filters['CreatedAtFrom']),
      CreatedAtTo: filterDate($event.filters['CreatedAtTo'])
    })
  }
}
