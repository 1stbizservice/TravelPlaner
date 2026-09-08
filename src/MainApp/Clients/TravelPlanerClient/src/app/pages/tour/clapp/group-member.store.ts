import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./base.store";
import {signalStore, type, withComputed, withFeature, withHooks, withMethods, withState} from "@ngrx/signals";
import {computed, inject} from "@angular/core";
import {GroupClient, GroupDto, GroupMemberDto} from "../../../api/generated-client";
import {GroupStore} from "./group.store";
import {GroupMember} from "../cldomain/group.model";
import {GroupMemberFilter, GroupMemberSort, GroupRepo} from "../cldomain/group.repo";


export interface GroupMemberState extends PageState<GroupMemberFilter> {

}
export const  GroupMemberEntityCfg : PageEntityConfig<GroupMember> = {entity: type<GroupMember>(), collection: 'GroupMember', selectId: (e)=> e.id};

export const InitGroupMemberState : GroupMemberState = {...DefaultInitPageState, Sorts: [GroupMemberSort.Name] };

export interface GroupMemberQueryParams extends PageQueryParams<GroupMemberFilter> {
    GroupId: string
}

export const GroupMemberStore = signalStore(
    withFeature((store, groupRepo = inject(GroupRepo) )=>
        withPagination({
            repoLoader: (p: GroupMemberQueryParams) => groupRepo.loadGroupMembers(p.GroupId, p.PageNumber, p.PageSize, p.Sorts ),
            entityConvert: groupRepo.groupMemberEntityConverter,
            pageEntityConfig: GroupMemberEntityCfg,
            initState: InitGroupMemberState
        })
    ),
    withComputed((store, groupStore = inject(GroupStore))=>({
        groupMemberQueryParams: computed<GroupMemberQueryParams| null>(()=> groupStore.selectedEntityId()
            ? {PageNumber: store.PageNumber(), PageSize: store.PageSize(), Sorts: store.Sorts(), Filter: store.Filter(), GroupId: groupStore.selectedEntity()?.id ?? ''}
            : null
        )
    })),
    withHooks({
        onInit: store => store.loadPage(store.groupMemberQueryParams)
    })
)
