import {GroupMember} from "../cldomain/group.model";
import {patchState, signalStore, withComputed, withMethods, withState} from "@ngrx/signals";
import {computed, inject} from "@angular/core";
import {GroupRepo} from "../cldomain/group.repo";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {catchError, distinctUntilChanged, EMPTY, expand, filter, last, pipe, switchMap, tap} from "rxjs";
import {CalculateNextPage, CalculateTotalPages} from "../../../utils/helpers/pages";
import {tapResponse} from "@ngrx/operators";

export enum RosterGroupStatus {Loading, Complete, Error}



interface RosterState {
    Members: Record<string, Record<string, GroupMember>>,
    Status: Record<string, RosterGroupStatus>,
    Totals: Record<string, number>
}
const RosterInitState : RosterState = {
    Members: {}, Status: {}, Totals: {}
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
            distinctUntilChanged(),
            filter((groupId: string)=> groupId !== '' && store.Status()[groupId] !== RosterGroupStatus.Loading),
            tap((groupId)=> patchState(store, (s)=> ({
                Status: {...s.Status, [groupId]: RosterGroupStatus.Loading}
            }) )),
            switchMap((groupId) =>{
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
        ))
    }))
)
