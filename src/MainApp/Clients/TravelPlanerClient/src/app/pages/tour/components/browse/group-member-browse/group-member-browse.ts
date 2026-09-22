import {Component, computed, inject} from "@angular/core";
import {GroupMemberStore} from "../../../clapp/group-member.store";
import {ListingPage, LPSort, LPStat} from "../../layouts/listing-page/listing-page";
import {TranslocoDirective} from "@jsverse/transloco";
import {GroupMemberFilterFields, GroupMemberSort} from "../../../cldomain/group.repo";
import {buildFilter, sortOptions} from "../../../../../utils/types/type-pivoter";
import {GroupStore} from "../../../clapp/group.store";
import {FilterValue} from "../../../cldomain/tour.service";
import {AppMemberRole} from "../../../../../api/generated-client";
import {MatIconModule} from "@angular/material/icon";
import {GroupMember} from "../../../cldomain/group.model";
import {DialogRef} from "@angular/cdk/dialog";

@Component({
  selector: "app-group-member-browse",
  imports: [
    ListingPage,
    TranslocoDirective, MatIconModule
  ],
  templateUrl: "./group-member-browse.html",
  styleUrl: "./group-member-browse.scss",
  providers: [GroupMemberStore]

})
export class GroupMemberBrowse {
  protected readonly memberStore = inject(GroupMemberStore);
  private readonly groupStore = inject(GroupStore);
  protected readonly memberFilters = GroupMemberFilterFields;
  protected readonly memberSorts: LPSort[] = sortOptions(GroupMemberSort);
  protected readonly memberStats = computed(()=> {
    let currentGroup = this.groupStore.selectedEntity();
    console.log(currentGroup)
    return {
      totalMembers: currentGroup?.totalMembers  ?? 0
    }
  })
  protected readonly ref = inject(DialogRef);

  protected readonly  members = computed(() => {
    let userMember = this.memberStore.UserMember();
    return this.memberStore.entities().map<MemberData>(m => ({
      id: m.id, name: m.name, groupId: m.id, groupRole: m.groupRole
      , removable: m.id !== userMember.id &&
          (userMember.isOwner || (m.groupRole === AppMemberRole.PARTICIPANT && userMember.role === AppMemberRole.PRIMARY))
    }));
  })

  protected readonly groupName = computed(()=> {
    let currentGroup = this.groupStore.selectedEntity();
    return currentGroup ? currentGroup.name : ''
  })
  constructor() {

  }


  protected setCriteria($event: { filters: Record<string, FilterValue>; sorts: string }) {
    if ( !this.memberStore.Sorts().includes($event.sorts))  this.memberStore.setSorts([$event.sorts]);
    this.memberStore.setFilter(buildFilter(this.memberFilters, $event.filters));
  }

  protected readonly AppMemberRole = AppMemberRole;

  protected canRemove(id: string) {
    return false;
  }

  protected confirmRemove(id: string) {

  }
}
export interface MemberData extends GroupMember {
  removable: boolean
}
