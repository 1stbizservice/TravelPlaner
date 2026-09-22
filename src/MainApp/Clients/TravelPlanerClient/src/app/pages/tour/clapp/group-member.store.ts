import {DefaultInitPageState, PageEntityConfig, PageQueryParams, PageState, withPagination} from "./base.store";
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
import {computed, inject} from "@angular/core";
import {AppMemberRole} from "../../../api/generated-client";
import {GroupStore} from "./group.store";
import {GroupMember} from "../cldomain/group.model";
import {EUserGroupMemberDto, GroupMemberFilter, GroupMemberSort, GroupRepo} from "../cldomain/group.repo";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {tapResponse} from "@ngrx/operators";
import {distinctUntilChanged, filter, pipe, switchMap, tap} from "rxjs";
import {isEqual} from "lodash"

export interface GroupMemberState extends PageState<GroupMemberFilter> {
    UserMember: EUserGroupMemberDto
}
export const  GroupMemberEntityCfg : PageEntityConfig<GroupMember> = {entity: type<GroupMember>(), name: 'GroupMember', selectId: (e)=> e.id};

export const InitGroupMemberState : GroupMemberState = {...DefaultInitPageState
    , Sorts: [GroupMemberSort.Name]
    , UserMember: {id: '', groupId: '', name: '', isOwner: false, role: AppMemberRole.PARTICIPANT}
    , Filter: {Name: undefined, Role: undefined}
};

export interface GroupMemberQueryParams extends PageQueryParams<GroupMemberFilter> {
    GroupId: string
}

export const GroupMemberStore = signalStore(
    withState(InitGroupMemberState),
    withFeature((store, groupRepo = inject(GroupRepo) )=>
        withPagination({
            repoLoader: (p: GroupMemberQueryParams) => groupRepo.loadGroupMembers(p.GroupId, p.PageNumber, p.PageSize, p.Sorts, p.Filter),
            entityConvert: groupRepo.groupMemberEntityConverter,
            pageEntityConfig: GroupMemberEntityCfg,

        })
    ),
    withComputed((store, groupStore = inject(GroupStore))=>({

        groupId : computed<string>(()=>  (groupStore.selectedEntityId() ?? '').toString() ),
        groupMemberQueryParams: computed<GroupMemberQueryParams| null>(()=> {
                let groupId = (groupStore.selectedEntityId() ?? '').toString();
                return groupStore.selectedEntityId()
                        ? {
                            PageNumber: store.PageNumber(),
                            PageSize: store.PageSize(),
                            Sorts: store.Sorts(),
                            Filter: store.Filter(),
                            GroupId: groupId
                        }
                    : null;
            }
        ),
    })),
    withMethods((store, groupRepo = inject(GroupRepo)) => ({
        loadUserMember: rxMethod<string>(
            pipe(
                filter((groupId) => groupId !== '' ),
                distinctUntilChanged(isEqual),
                tap(()=> patchState(store, {Loading: true})),
                switchMap((groupId)=> groupRepo.loadUserMember(groupId).pipe(
                    tapResponse({
                        next: (memberDto)=> {
                            patchState(store, {UserMember: memberDto})
                        },
                        error: (error) => patchState(store, {Errors: `cannot-load-user-member`}),
                        finalize: ()=> {patchState(store, {Loading: false})}
                    })
                ))
            )
        ),

    })),
    withHooks({
        onInit: store => {
            store.loadPage(store.groupMemberQueryParams);
            store.loadUserMember(store.groupId);
        }
    })
)

