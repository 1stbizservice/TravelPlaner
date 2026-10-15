import {DefaultInitPageState, PageEntityConfig, PageQueryParams, PageState, withPagination} from "./pager.feature-store";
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

import {GroupStore} from "./group.store";
import { GroupMember} from "../cldomain/group.model";
import { GroupMemberFilter, GroupMemberSort, GroupRepo} from "../cldomain/group.repo";

import {addEntity, updateEntity, upsertEntities, withEntities} from "@ngrx/signals/entities";


export interface GroupMemberState extends PageState<GroupMemberFilter> {
}
export const  GroupMemberEntityCfg : PageEntityConfig<GroupMember> = {entity: type<GroupMember>(), name: 'GroupMember', selectId: (e)=> e.id};

export const InitGroupMemberState : GroupMemberState = {...DefaultInitPageState
    , Sorts: [GroupMemberSort.Name]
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

        addMember: (member: Omit<GroupMember, 'id'| 'groupId'>) => {
            const groupId = store.groupId();
            const newMember: GroupMember = {
                id: crypto.randomUUID(),
                name: member.name,
                groupId: groupId,
                groupRole: member.groupRole
            };
            patchState(store, addEntity(newMember));
        },
        updateMember: (member: Partial<Omit<GroupMember, 'groupId'>> & Pick<GroupMember, 'id'>) => {
            patchState(store, updateEntity({id: member.id
                , changes: (entity)=> member}))
        }

    })),
    withHooks({
        onInit: store => {
            store.loadPage(store.groupMemberQueryParams);
        }
    })
)


