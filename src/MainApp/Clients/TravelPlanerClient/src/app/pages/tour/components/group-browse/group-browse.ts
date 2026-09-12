import {Component, computed, inject, Injector} from "@angular/core";
import {ListingPage, LPFilterType, LPSort, LPStat} from "../layouts/listing-page/listing-page";
import {GroupStore} from "../../clapp/group.store";
import {TranslocoDirective} from "@jsverse/transloco";
import {filterDate, filterStr, FilterValue} from "../../cldomain/tour.service";
import {MatCardModule} from "@angular/material/card";
import {Date2String} from "../../../../services/date2-string";
import {GroupFilter, GroupFilterFields, GroupSort} from "../../cldomain/group.repo";
import {buildFilter, sortOptions} from "../../../../utils/types/type-pivoter";
import {SignalStoreFeature} from "@ngrx/signals";
import {MatDialog} from "@angular/material/dialog";
import {GroupMemberBrowse} from "../group-member-browse/group-member-browse";
import {GroupMembersDrawer} from "../../../../services/group-members-drawer";

@Component({
  selector: "app-group-browse",
  imports: [
    ListingPage,
    TranslocoDirective, MatCardModule
  ],
  templateUrl: "./group-browse.html",
  styleUrl: "./group-browse.scss",
})
export class GroupBrowse  {
  protected readonly groupStore  = inject(GroupStore);
  protected readonly d2s = inject(Date2String);
  protected readonly groupFilters = GroupFilterFields;
  private readonly memberDrawer = inject(GroupMembersDrawer);
  private injector = inject(Injector);


  protected readonly groupStats = computed<LPStat[]>(()=> {
    let stats = this.groupStore.Stat();

    if (stats) {
      return Object.keys(stats).map(s=> ({name: s, value:
           s === 'latestCreation' ? this.d2s.tryFormat(stats[s]) : stats[s]
      }))
    }
    return <LPStat[]>[];
  })
  constructor() {

  }

  protected readonly groupSorts: LPSort[] = sortOptions(GroupSort);

  protected setCriteria($event: { filters: Record<string, FilterValue>; sorts: string }) {
    if ( !this.groupStore.Sorts().includes($event.sorts))  this.groupStore.setSorts([$event.sorts]);
    this.groupStore.setFilter(
        buildFilter( GroupFilterFields, $event.filters)
    )
  }

  protected openMemberPage(groupId: string, e: MouseEvent) {
    this.groupStore.setSelectedEntityId(groupId);
    this.memberDrawer.open(e, this.injector);

  }
}
