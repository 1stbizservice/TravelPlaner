import {DefaultInitPageState, PageEntityConfig, PageQueryParams, PageState, withPagination} from "./pager.feature-store";
import { Room} from "../cldomain/tour.model";

import {
    patchState,
    signalStore,
    type,
    withComputed,
    withFeature,
    withHooks,
    withMethods, withProps,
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
import {DraftSlice, emptyDraft} from "./shared/draft-slice/draft-slice";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {pipe, tap} from "rxjs";


const RoomEntityConfig : PageEntityConfig<Room> = {entity: type<Room>(), name: 'Room', selectId: (e)=> e.id}

interface RoomState extends PageState<RoomFilter> {
    MaxRoomSize : number; TripId: string
}
const RoomInitState : RoomState = {...DefaultInitPageState, Sorts : [RoomSortCategory.name], MaxRoomSize: 5
    , TripId: ''}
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
                  , rosterStore = inject(RosterStore)

        ) => ({
        RoomQueryParams: computed<RoomQueryParams | null>(()=> {
            return groupStore.selectedEntity()  && store.TripId()
                ? {GroupId: groupStore.selectedEntity()?.id ?? '', TripId:  store.TripId(), PageNumber: store.PageNumber(), PageSize: store.PageSize(), Filter: store.Filter(), Sorts: store.Sorts()}
                : null
            }
        ),

    })),


    withMethods((store)=> ({
        setTripId: rxMethod<string>(
            pipe(
                tap((tripId)=> patchState(store, {TripId: tripId}))
            )
        )
    })),
    withHooks({
        onInit: (store)=> store.loadPage(store.RoomQueryParams)
    })
)


