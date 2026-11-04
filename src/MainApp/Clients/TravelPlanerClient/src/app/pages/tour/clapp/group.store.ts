import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./pager.feature-store";
import {
    patchState,
    signalStore,
    type,
    withComputed,
    withFeature,
    withHooks,
    withMethods,
    withState
} from "@ngrx/signals";
import {computed, DestroyRef, inject} from "@angular/core";
import {AppMemberRole, GroupClient, GroupDto} from "../../../api/generated-client";
import {Group, GroupMember} from "../cldomain/group.model";
import {EUserGroupMemberDto, GroupFilter, GroupRepo, GroupSort, GroupStat} from "../cldomain/group.repo";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {distinctUntilChanged, filter, pipe, switchMap, tap} from "rxjs";
import {tapResponse} from "@ngrx/operators";
import {RosterStore} from "./members-roster.store";
import {isEqual} from "lodash";
import {withSaveSelected} from "./save-selected.feature-store";


export interface GroupState extends PageState<GroupFilter> {
    Stat: GroupStat | null
}
export const  GroupEntityCfg : PageEntityConfig<Group> = {entity: type<Group>(), name: 'Group', selectId: (e)=> e.id};

export const InitGroupState : GroupState = {...DefaultInitPageState, Sorts: [GroupSort.CreatedAtAsc]
    , Filter: {Name: undefined, CreatedAtFrom: undefined, CreatedAtTo: undefined}
    , Stat: null
};

export interface GroupQueryParams extends PageQueryParams<GroupFilter> {

}
export const GroupStore = signalStore(
    { providedIn: 'root' },
    withState(InitGroupState),
    withFeature((store, groupRepo = inject(GroupRepo))=>
        withPagination({
            repoLoader: (p)=> groupRepo.loadGroups(p.PageNumber, p.PageSize, p.Sorts, p.Filter),
            entityConvert: groupRepo.groupEntityConverter,
            pageEntityConfig: GroupEntityCfg,
        })
    ),
    withFeature(store=> withSaveSelected('group', store.selectedEntityId, (selectedId)=> patchState(store, {selectedEntityId: selectedId}))),
    withComputed((store) => ({
        groupQueryParams: computed<GroupQueryParams>(()=> ({PageNumber: store.PageNumber(),PageSize: store.PageSize(), Sorts: store.Sorts(), Filter: store.Filter() })),
        currentGroupId: computed<string>(() => store.selectedEntityId()?.toString() ?? '')
    })),
    withMethods((store, groupRepo = inject(GroupRepo))=>({
        loadGroupsStat: rxMethod(()=> groupRepo.loadGroupsStat().pipe(
                tapResponse({
                    next: (statResult) => patchState(store, {Stat: statResult}),
                    error: (err) => {}
                })
            )
        ),
    })),
    withMethods((store)=>({
        reloadAll: () => {
            patchState(store, {PageNumber: -1});
            store.loadGroupsStat(null);
            console.log('reload all groups');
        }
    })),

    withHooks({
        onInit: (store) => {
            store.loadPage(store.groupQueryParams);
            void store.loadGroupsStat(null);

        },

    })
)

