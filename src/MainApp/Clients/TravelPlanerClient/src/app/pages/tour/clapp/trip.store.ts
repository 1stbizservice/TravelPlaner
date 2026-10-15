import { TourStore} from "./tour.store";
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
import { Trip} from "../cldomain/tour.model";
import {computed, inject} from "@angular/core";

import {GroupStore} from "./group.store";
import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./pager.feature-store";
import {TripRepo, TripFilter, TripSortCategory} from "../cldomain/trip.repo";
import {addEntity, EntityId, removeEntity, setEntity, updateEntity} from "@ngrx/signals/entities";


const TripEntityConfig : PageEntityConfig<Trip> = {entity: type<Trip>(), name: 'Trip', selectId: (e)=> e.id}

interface TripState extends PageState<TripFilter> {
}
const TripInitState : TripState = {...DefaultInitPageState, Sorts : [TripSortCategory.DateFromAsc], Filter: {Location: undefined, DateFrom: undefined, DateTo: undefined}}
interface TripQueryParams extends PageQueryParams<TripFilter>{
    GroupId: string, TourId: string
}
export  const TripStore = signalStore(
    withState(TripInitState),
    withFeature((store, tripRepo = inject(TripRepo)) => withPagination(
        {
            entityConvert: tripRepo.TripEntityConvert, pageEntityConfig: TripEntityConfig
            , repoLoader: (q: TripQueryParams ) => tripRepo.loadTrips(q.TourId, q.GroupId, q.PageSize, q.PageNumber, q.Sorts, q.Filter.Location, q.Filter.DateFrom, q.Filter.DateTo)
        }
    )),
    withComputed((store, groupStore = inject(GroupStore), tourStore = inject(TourStore)) => ({
        TripQueryParams: computed<TripQueryParams | null>(()=> {
                const groupId : string | null = groupStore.selectedEntityId()?.toString() ?? null;
                const tourId : string | null = tourStore.selectedEntityId()?.toString() ?? null;
                if (groupId === null || tourId === null) return  null;
                return {GroupId: groupId, TourId: tourId, PageNumber: store.PageNumber(), PageSize: store.PageSize(), Filter: store.Filter(), Sorts: store.Sorts()}

            }
        ),
        TripId: computed<string>(()=> store.selectedEntityId()?.toString() ?? ''),
    })),
    withMethods((store) => ({
        removeTrip: (tripId: string) => {
            patchState(store, removeEntity(tripId));
            if (store.selectedEntityId() === tripId) store.setSelectedEntityId('');
        },
        updateTrip: (value: Partial<Trip>, id: EntityId) => {
            patchState(store, updateEntity({id: id, changes: entity => value}) )
        },
        addTrip: (value: Omit<Trip, 'id' | 'allocs'>) => {
            const tripId = crypto.randomUUID()
            const newTrip : Trip = {
                id: tripId,
                location : value.location,
                dateFrom: value.dateFrom,
                dateTo: value.dateTo,
                allocs: {
                    tripId: tripId, memberCount: 0, roomCount: 0
                }
            }
            patchState(store, addEntity(newTrip));
            store.setSelectedEntityId(tripId);
            return tripId;
        }
    })),
    withHooks({
        onInit: (store)=> store.loadPage(store.TripQueryParams)
    })
)
