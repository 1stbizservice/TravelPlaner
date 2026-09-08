import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./base.store";
import {signalStore, type, withComputed, withFeature, withHooks, withMethods, withState} from "@ngrx/signals";
import {computed, inject} from "@angular/core";
import {GroupClient, GroupDto} from "../../../api/generated-client";
import {Group} from "../cldomain/group.model";
import {GroupFilter, GroupRepo, GroupSort} from "../cldomain/group.repo";


export interface GroupState extends PageState<GroupFilter> {

}
export const  GroupEntityCfg : PageEntityConfig<Group> = {entity: type<Group>(), collection: 'Group', selectId: (e)=> e.id};

export const InitGroupState : GroupState = {...DefaultInitPageState, Sorts: [GroupSort.CreatedAtAsc], Filter: {}};

export interface GroupQueryParams extends PageQueryParams<GroupFilter> {

}
export const GroupStore = signalStore(
    withFeature((store, groupRepo = inject(GroupRepo))=>
        withPagination({
            repoLoader: (p)=> groupRepo.loadGroups(p.PageNumber, p.PageSize, p.Sorts, p.Filter),
            entityConvert: groupRepo.groupEntityConverter,
            pageEntityConfig: GroupEntityCfg,
            initState: InitGroupState
        })
    ),
    withComputed((store) => ({
        groupQueryParams: computed<GroupQueryParams>(()=> ({PageNumber: store.PageNumber(),PageSize: store.PageSize(), Sorts: store.Sorts(), Filter: store.Filter() }))
    })),
    withHooks({
        onInit: store => store.loadPage(store.groupQueryParams)
    })
)

