import {GroupMember} from "../cldomain/group.model";
import {patchState, signalStore, withComputed, withHooks, withMethods, withState} from "@ngrx/signals";
import {computed, inject} from "@angular/core";
import {EUserGroupMemberDto, GroupRepo} from "../cldomain/group.repo";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {catchError, distinctUntilChanged, EMPTY, expand, filter, last, pipe, switchMap, tap} from "rxjs";
import {CalculateNextPage, CalculateTotalPages} from "../../../utils/helpers/pages";
import {tapResponse} from "@ngrx/operators";
import {AppMemberRole} from "../../../api/generated-client";
import {isEqual} from "lodash";
import {GroupStore} from "./group.store";

export enum RosterGroupStatus {Loading, Complete, Error}



interface RosterState {
    Members: Record<string, Record<string, GroupMember>>,
    Status: Record<string, RosterGroupStatus>,
    Totals: Record<string, number>,
    UserMember: EUserGroupMemberDto
}
const RosterInitState : RosterState = {
    Members: {}, Status: {}, Totals: {}
    , UserMember: {id: '', groupId: '', name: '', isOwner: false, role: AppMemberRole.PARTICIPANT}

}
interface RosterQuery {
    GroupId: string, PageNumber: number
}
const LoadPageSize : number = 60;
export const RosterStore = signalStore(
    {providedIn: 'root'},
    withState(RosterInitState),
    withComputed((store)=> ({
        PartialCompleted: computed<Record<string, boolean>>(()=>{
            let result : Record<string, boolean> = {};
            Object.entries(store.Status()).forEach(([groupId, status])=> {
                    result[groupId] =  status === RosterGroupStatus.Error && Object.keys(store.Members()[groupId]).length !== 0
                }
            )
            return result;
        })
    })),
    withMethods((store, groupRepo = inject(GroupRepo))=> ({
        load: rxMethod<string>(pipe(
            distinctUntilChanged(isEqual),
            filter((groupId: string)=> groupId !== '' && store.Status()[groupId] !== RosterGroupStatus.Loading),
            tap((groupId)=> patchState(store, (s)=> ({
                Status: {...s.Status, [groupId]: RosterGroupStatus.Loading}
            }) )),
            switchMap((groupId) =>{
                console.log(`load rosters for ${groupId}`);
                return groupRepo.loadGroupMembers(groupId, 1, LoadPageSize, [], {}).pipe(
                    expand(page => {
                        let totalPages =  CalculateTotalPages(page.pageSize, page.total);
                        let nextPage = CalculateNextPage(page.pageNumber, totalPages);
                        return page.pageNumber < totalPages ? groupRepo.loadGroupMembers(groupId, nextPage, LoadPageSize, [], {}) : EMPTY
                    }),
                    tap(page => {
                        patchState(store, (s) => ({
                            Totals: {...s.Totals, [groupId]: page.total},
                            Members: {
                                ...s.Members,
                                [groupId]: {
                                    ...s.Members[groupId], ...Object.fromEntries(page.payload.map((m) => [m.id, {
                                        id: m.id,
                                        name: m.name,
                                        groupId: m.groupId,
                                        groupRole: m.role
                                    }]))
                                }
                            }
                        }));
                    }),
                    last(null, null),
                    tap(()=> {
                        patchState(store, (s) => ({
                            Status: {...s.Status, [groupId]: RosterGroupStatus.Complete}
                        }))
                    }),
                    catchError(err=> {
                        console.log(err);
                        patchState(store, (s) => ({
                            Status: {...s.Status, [groupId]: RosterGroupStatus.Error}
                        }));
                        return EMPTY;
                    })

                )

                //T = 500, L = 120, S = 60, P = ?
                // C = L/S = 120/60 = 2
                // P = C + 1


            })
        )),
        loadUserMember: rxMethod<string>(
            pipe(
                filter((groupId) => groupId !== '' ),
                distinctUntilChanged(isEqual),
                // tap((groupId: string)=> patchState(store, {Status: {...store.Status(), [groupId]: RosterGroupStatus.Loading}})),
                switchMap((groupId)=> groupRepo.loadUserMember(groupId).pipe(
                    tapResponse({
                        next: (memberDto)=> {
                            patchState(store, {UserMember: memberDto})
                        },
                        error: (error) => patchState(store, {Status: {...store.Status(), [groupId]: RosterGroupStatus.Error}}),
                        // finalize: ()=> {patchState(store, {Status: {...store.Status(), [groupId]: RosterGroupStatus.Complete}})}
                    })
                ))
            )
        )
    })),
    withHooks({
        onInit: (store, groupStore = inject(GroupStore)) => {
            store.load(groupStore.currentGroupId);
            store.loadUserMember(groupStore.currentGroupId);
        }
    })

)



