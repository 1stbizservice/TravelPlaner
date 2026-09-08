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
} from "./base.store";
import {TourRepo, TripFilter, TripSortCategory} from "../cldomain/tour.repo";


const TripEntityConfig : PageEntityConfig<Trip> = {entity: type<Trip>(), collection: 'Trip', selectId: (e)=> e.id}

interface TripState extends PageState<TripFilter> {
}
const TripInitState : TripState = {...DefaultInitPageState, Sorts : [TripSortCategory.dateFromAsc]}
interface TripQueryParams extends PageQueryParams<TripFilter>{
    GroupId: string, TourId: string
}
export  const TripStore = signalStore(
    withFeature((store, tourRepo = inject(TourRepo)) => withPagination(
        {
            entityConvert: tourRepo.TripEntityConvert, pageEntityConfig: TripEntityConfig, initState: TripInitState
            , repoLoader: (q: TripQueryParams ) => tourRepo.loadTrips(q.TourId, q.GroupId, q.PageSize, q.PageNumber, q.Sorts, q.Filter.TripId, q.Filter.Location, q.Filter.DateFrom, q.Filter.DateTo)
        }
    )),
    withComputed((store, groupStore = inject(GroupStore), tourStore = inject(TourStore)) => ({
        TripQueryParams: computed<TripQueryParams | null>(()=> groupStore.selectedEntity() && tourStore.selectedEntity()
            ? {GroupId: groupStore.selectedEntity()?.id ?? '', TourId: tourStore.selectedEntity()?.id ?? '', PageNumber: store.PageNumber(), PageSize: store.PageSize(), Filter: store.Filter(), Sorts: store.Sorts()}
            : null
        )
    })),
    withHooks({
        onInit: (store)=> store.loadPage(store.TripQueryParams)
    })
)
