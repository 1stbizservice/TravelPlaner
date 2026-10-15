import {Component, computed, inject, Injector} from "@angular/core";
import {ListingPage, LPFilterType, LPSort, LPStat} from "../../layouts/listing-page/listing-page";
import {GroupStore} from "../../../clapp/group.store";
import {TranslocoDirective} from "@jsverse/transloco";
import {filterDate, filterStr, FilterValue} from "../../../cldomain/tour.service";
import {MatCardModule} from "@angular/material/card";
import { LocalDatePipe} from "../../../../../services/date2-string";
import {GroupFilter, GroupFilterFields, GroupSort} from "../../../cldomain/group.repo";
import {buildFilter, sortOptions} from "../../../../../utils/types/type-pivoter";
import {SignalStoreFeature} from "@ngrx/signals";
import {MatDialog} from "@angular/material/dialog";
import {GroupMemberBrowse} from "../group-member-browse/group-member-browse";
import {SidePanelDrawer} from "../../../../../services/side-panel-drawer";
import {MatIcon} from "@angular/material/icon";
import {ActivatedRoute, Router} from "@angular/router";
import {Card} from "../../layouts/card/card";
import {Dialog} from "@angular/cdk/dialog";
import {GroupForm} from "../../form/group-form/group-form";
import {Overlay} from "@angular/cdk/overlay";

@Component({
  selector: "app-group-browse",
    imports: [
        ListingPage,
        TranslocoDirective, MatCardModule, Card, LocalDatePipe
    ],
  providers: [LocalDatePipe],
  templateUrl: "./group-browse.html",
  styleUrl: "./group-browse.scss",
})
export class GroupBrowse  {
  protected readonly groupStore  = inject(GroupStore);
  private readonly localDate = inject(LocalDatePipe);
  protected readonly groupFilters = GroupFilterFields;
  private readonly memberDrawer = inject(SidePanelDrawer);
  private injector = inject(Injector);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly dialog = inject(Dialog);
  private readonly overlay = inject(Overlay);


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
    e.stopPropagation();
    this.groupStore.setSelectedEntityId(groupId);
    this.memberDrawer.open(e, this.injector, GroupMemberBrowse);

  }

  protected openGroupDetail(groupId: string) {
    this.groupStore.setSelectedEntityId(groupId);
    this.router.navigate(['tours'], { relativeTo: this.route }).then();


  }

  protected openGroupForm(groupId?: string) {
    groupId ? this.groupStore.setSelectedEntityId(groupId) : this.groupStore.setSelectedEntityId('')

    this.dialog.open(GroupForm, {
      injector: this.injector,
      scrollStrategy: this.overlay.scrollStrategies.block(),
    })
  }

  protected emptySelected() {
    console.log('blurring')
    this.groupStore.setSelectedEntityId('');
  }
}
