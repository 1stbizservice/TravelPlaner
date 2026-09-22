import {DefaultInitPageState, PageEntityConfig, PageQueryParams, PageState, withPagination} from "./base.store";
import {MemberRoomInfo, Room, RoomMemberMap} from "../cldomain/tour.model";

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
import {TourStore} from "./tour.store";
import {RoomFilter, RoomSortCategory, TripRepo} from "../cldomain/trip.repo";
import {RosterGroupStatus, RosterStore} from "./members-roster.store";
import {addEntities, addEntity, removeEntity, updateEntity} from "@ngrx/signals/entities";
import {TripStore} from "./trip.store";
import {GroupMember} from "../cldomain/group.model";


const RoomEntityConfig : PageEntityConfig<Room> = {entity: type<Room>(), name: 'Room', selectId: (e)=> e.id}

interface RoomState extends PageState<RoomFilter> {
    MaxRoomSize : number;
}
const RoomInitState : RoomState = {...DefaultInitPageState, Sorts : [RoomSortCategory.name], MaxRoomSize: 5}
interface RoomQueryParams extends PageQueryParams<RoomFilter>{
    GroupId: string, TripId: string
}

export  const RoomStore = signalStore(
    withState(RoomInitState),
    withFeature((store, tripRepo = inject(TripRepo)) => withPagination(
        {
            entityConvert: tripRepo.RoomEntityConvert, pageEntityConfig: RoomEntityConfig
            , repoLoader: (q: RoomQueryParams ) => tripRepo.loadRooms(q.TripId,q.GroupId, q.PageSize, q.PageNumber, q.Sorts, q.Filter.name)
        }
    )),
    withComputed((store
                  , groupStore = inject(GroupStore)
                  , tripStore = inject(TripStore)
                  , rosterStore = inject(RosterStore)
        ) => ({
        RoomQueryParams: computed<RoomQueryParams | null>(()=> {
            return groupStore.selectedEntity()  && tripStore.selectedEntity()
                ? {GroupId: groupStore.selectedEntity()?.id ?? '', TripId: tripStore.selectedEntity()?.id ?? '', PageNumber: store.PageNumber(), PageSize: store.PageSize(), Filter: store.Filter(), Sorts: store.Sorts()}
                : null
            }
        ),
        GroupRosters : computed<Record<string, GroupMember>>(()=> {
            const groupId = groupStore.selectedEntityId();
            if (!groupId) return {};
            const loadStatus = rosterStore.Status()[groupId];
            if (loadStatus === RosterGroupStatus.Error && !rosterStore.PartialCompleted()[groupId])
                return {};
            return rosterStore.Members()[groupId]
        }),

    })),
    withComputed((store) => ({
        AssignedMembers: computed<RoomMemberMap[]>(()=> {
            const rosters = store.GroupRosters();
            const rooms = store.entities();
            return  rooms.map(room => {
                return {
                    roomId: room.id,
                    name: room.name,
                    members: Array.from(room.memberIds).map(memberId => rosters[memberId])
                }
            });
        }),
        UnassignedMembers: computed<RoomMemberMap>(() => {
            const rooms =  store.entities();
            const assignedIds = rooms.flatMap(r=> Array.from(r.memberIds));

            const rosters =  store.GroupRosters();
            const map = Object.entries(rosters).filter(r => !assignedIds.includes(r[0])).map(r=> r[1]);
            return {
                roomId: '', name: '', members: map
            }
        }),
    })),
    withComputed(store => ({
        MemberAssignments: computed<MemberRoomInfo[]>(()=> {
            const join = [...store.AssignedMembers(), store.UnassignedMembers()];
            return join
                .flatMap(a => a.members
                    .map(m=> ({
                        id: m.id, name: m.name, roomId: a.roomId, roomName: a.name
                    }))
                )
        })
    })),
    withMethods((store)=> ({
        addRoom: (count: number, roomNamePrefix?: string ) => {
            if (count < 1) return;
            patchState(store, addEntities(Array.from({length: count}, (_, index) =>
                ( {id: crypto.randomUUID().toString(), name: `${roomNamePrefix ?? ''}  ${store.entities().length + index + 1 }`, memberIds: new Set<string>() })
            )))
        },
        removeRoom: (roomId: string) => patchState(store, removeEntity(roomId)),
        renameRoom: (id: string, updatedName: string) => {
            patchState(store, updateEntity({id: id, changes: (room) => ({name: updatedName})}))
        },
        removeRoomMember: (roomId: string, memberId: string) => {
            const members =  new Set<string>(store.entityMap()[roomId].memberIds);
            members.delete(memberId);
            patchState(store, updateEntity({id: roomId, changes: (room) => ({memberIds: members })} ))
        },
        addRoomMembers: (roomId: string, memberIds: string[]) => {
            const members =  new Set<string>(
                [...store.entityMap()[roomId].memberIds, ...memberIds]
            );
            patchState(
                store, updateEntity({id: roomId, changes: (room) => ({memberIds:members
                })}))
        },
    })),
    withHooks({
        onInit: (store)=> store.loadPage(store.RoomQueryParams)
    })
)


