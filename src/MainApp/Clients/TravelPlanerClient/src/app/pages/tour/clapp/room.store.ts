import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./base.store";
import {Room} from "../cldomain/tour.model";

import {signalStore, type, withComputed, withFeature, withHooks, withState} from "@ngrx/signals";
import {computed, inject} from "@angular/core";
import {GroupStore} from "./group.store";
import {TourStore} from "./tour.store";
import {ERoomDto, RoomFilter, RoomSortCategory, TourRepo} from "../cldomain/tour.repo";


const RoomEntityConfig : PageEntityConfig<Room> = {entity: type<Room>(), name: 'Room', selectId: (e)=> e.id}

interface RoomState extends PageState<RoomFilter> {
}
const RoomInitState : RoomState = {...DefaultInitPageState, Sorts : [RoomSortCategory.name]}
interface RoomQueryParams extends PageQueryParams<RoomFilter>{
    GroupId: string, TripId: string
}

export  const RoomStore = signalStore(
    withState(RoomInitState),
    withFeature((store, tourRepo = inject(TourRepo)) => withPagination(
        {
            entityConvert: tourRepo.RoomEntityConvert, pageEntityConfig: RoomEntityConfig
            , repoLoader: (q: RoomQueryParams ) => tourRepo.loadRooms(q.TripId,q.GroupId, q.PageSize, q.PageNumber, q.Sorts,  q.Filter.RoomId, q.Filter.RoomName)
        }
    )),
    withComputed((store, groupStore = inject(GroupStore), tripStore = inject(TourStore)) => ({
        RoomQueryParams: computed<RoomQueryParams | null>(()=> groupStore.selectedEntity()  && tripStore.selectedEntity()
            ? {GroupId: groupStore.selectedEntity()?.id ?? '', TripId: tripStore.selectedEntity()?.id ?? '', PageNumber: store.PageNumber(), PageSize: store.PageSize(), Filter: store.Filter(), Sorts: store.Sorts()}
            : null
        )
    })),
    withHooks({
        onInit: (store)=> store.loadPage(store.RoomQueryParams)
    })
)
