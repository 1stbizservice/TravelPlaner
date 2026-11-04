import {AppMemberRole} from "../../../api/generated-client";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {distinctUntilChanged, filter, pipe, tap} from "rxjs";
import {isEqual} from "lodash"
import {CalculatePageFirstIndex, CalculatePageLastIndex, CalculateTotalPages} from "../../../utils/helpers/pages";
import {RosterStore} from "./members-roster.store";
import {UserStore} from "../../../services/user-service";
import {DraftGroupMember, Group, GroupMember} from "../cldomain/group.model";
import {EUserGroupMemberDto, GroupRepo} from "../cldomain/group.repo";
import {
    patchState,
    signalStore,
    signalStoreFeature, type,
    withComputed, withFeature,
    withHooks,
    withMethods,
    withState
} from "@ngrx/signals";
import {computed, inject, Signal} from "@angular/core";
import {GroupStore} from "./group.store";
import {SelectionId, SelectionService} from "./shared/selection/selection-service";
import {withSelection} from "./selection.feature-store";


interface GroupMemberDraftState {
    added: Record<string, GroupMember>, updated: Record<string, Partial<GroupMember>>
    deleted: Set<string>,
    selectedRoomIds: Set<string>,
    name: string, description: string, groupId: string | null, filter: {
        name?: string, pageNumber: number, showInvalid?: boolean
    }
}
const initGroupMemberDraftState : GroupMemberDraftState = {
    name: '', description: '', groupId: null, added: {}, updated: {}, deleted: new Set<string>(), selectedRoomIds: new Set<string>(), filter: {
        pageNumber: 1,
    }
}

export const TablePageSize = 50;

const defaultUserId = crypto.randomUUID();
const defaultGroupId = crypto.randomUUID();


export const GroupMemberDraftStore = signalStore(
    withState(initGroupMemberDraftState),
    withComputed((store
                  , rosterStore = inject(RosterStore)
                    , userStore = inject(UserStore)
    )=> ({
        baseEntities: computed(()=> {
            const groupId = store.groupId();
            if (!groupId) return [{id: defaultUserId, groupRole: AppMemberRole.PARTICIPANT, groupId: '', name: ''}]

            const groupMembers = rosterStore.Members()[groupId] ?? [];

            return Object.values(groupMembers);
        }),
        userMember: computed<EUserGroupMemberDto>(()=> {
            const userMember = rosterStore.UserMember();
            const userName = userStore.displayName();
            if (userMember.id === '') return {
                id: defaultUserId, groupId: store.groupId() ?? '', name: userName, role: AppMemberRole.PRIMARY, isOwner: true
            };
            return  userMember;
        })
    })),
    withComputed((store, groupRepo = inject(GroupRepo)) => ({
        mergedEntities: computed(()=> {
            const userMember = store.userMember();
            const base = store.baseEntities();
            const updated = store.updated();
            const added = store.added();
            const deleted = store.deleted();
            console.log('re-computed merge');

            return base
                .concat(Object.values(added))
                .map(m => updated[m.id] ? {...m, ...updated[m.id]} : m)

                .filter(m => !deleted.has(m.id))
                .map<DraftGroupMember>((m, i) => {
                    const isSelf = m.id === userMember.id;
                    return {
                        id: m.id
                        , groupRole: isSelf ? userMember.role : m.groupRole
                        , name: isSelf ? userMember.name : m.name
                        , index: i
                        , ...groupRepo.extractPermission(store.userMember(), m)
                    }
                });
        }),
        selectableRoles: computed(()=> groupRepo.availableRolesToAdd(store.userMember()))
    })),
    withComputed((store )=> ({
        filteredEntities: computed(()=> {
            const members = store.mergedEntities();
            const filteredName = store.filter().name;
            const pageNumber = store.filter().pageNumber;
            const showInvalid = store.filter().showInvalid;
            const start = CalculatePageFirstIndex(pageNumber, TablePageSize);
            const end = CalculatePageLastIndex(pageNumber, TablePageSize);
            const result = showInvalid
                ?  members.filter(m => m.name === '')
                : members
                    .filter(m=> !filteredName || m.name.toLowerCase().includes(filteredName));
            console.log(result);
            console.log(start, end);
            return result.slice(start, end);

        }),
        valid: computed(()=> store.mergedEntities().some(m=>m.name === '')),
        totalRecords: computed(()=> {
            return store.mergedEntities().length;
        })
    })),
    withComputed((store)=> ({
        selectableIds: computed(()=> new Set(store.mergedEntities().filter(m=> m.canDelete).map(m=>m.id))),
        filteredSelectableIds: computed(()=> new Set(store.filteredEntities().filter(m=>m.canChangeRole).map(m=>m.id))),

    })),
    withFeature(store => withSelection(
        store.selectableIds, store.filteredSelectableIds, store.selectedRoomIds, (selectedIds) => patchState(store, {selectedRoomIds: selectedIds})
    )),
    withMethods((store)=> ({
        inferGroup: rxMethod<Group | null>(
            pipe(
                filter(group => group !== null),
                distinctUntilChanged(isEqual),
                tap((group: Group) => {

                    patchState(store, {name: group.name, groupId: group.id, description: group.description})
                }),
            )
        ),
        setFilterName: (name: string) => {
            patchState(store, {filter: {...store.filter(), name: name}})
        },
        toPage: (page: number) => {
            patchState(store, {filter: {...store.filter(), pageNumber: page}})
        },
        addMember: (member: {name: string, groupRole: AppMemberRole}) : string  => {
            const groupId = store.groupId() ?? '';
            const newMember : GroupMember  = {id: crypto.randomUUID(), name: member.name, groupRole: member.groupRole, groupId: groupId};
            patchState(store, {added: {...store.added(), [newMember.id]: newMember} });
            return newMember.id;
        },
        updateMember: (member: Partial<GroupMember> & Pick<GroupMember, 'id'>) => {
            if (store.userMember().id === member.id) return;
            patchState(store, {updated: {...store.updated(), [member.id]: {...store.updated()[member.id], ...member } }})
        },
        deleteMember: (id: string) => {
            if (store.userMember().id === id) return;
            const deleted = new Set(store.deleted());
            deleted.add(id);
            patchState(store, {deleted: deleted})
        },
        save: () => {
            const deleted = store.baseEntities().filter(m => store.deleted().has(m.id));
            let updated = Object.values(store.updated());
            let added = Object.values(store.added());
            const isCreate = store.groupId() === null;
            const groupId = store.groupId() ?? crypto.randomUUID();

            const group : Omit<Group, 'totalMembers' | 'createdAt' > = {id: groupId, name: store.name(), description: store.description() };
            if (isCreate) {
                updated = updated.map(m=> ({...m, groupId: groupId}));
                added = added.map(m=> ({...m, groupId: groupId}));
            }
            if (deleted.length > 0 ) {
                // api delete
            }
            if (updated.length > 0) {
                //api update
            }
            if (added.length > 0) {
                //api add
            }


        }

    })),
    withHooks({
        onInit: (store
            , groupStore = inject(GroupStore)
            , userStore = inject(UserStore)
        )=> {
            store.inferGroup(groupStore.selectedEntity);


        }
    })
)
