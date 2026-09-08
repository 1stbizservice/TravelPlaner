import { Tour, TourStatus} from "../cldomain/tour.model";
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

import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./base.store";
import {GroupStore} from "./group.store";
import {ETourDto, TourFilter, TourRepo, TourSortCategory} from "../cldomain/tour.repo";



export const TourEntityCfg : PageEntityConfig<Tour> =  {entity: type<Tour>(), collection: 'Tour', selectId: (e)=> e.id};

export interface TourState extends PageState<TourFilter>{

}
const TourInitState :TourState  = {
    ...DefaultInitPageState, Sorts: [TourSortCategory.statusAsc]
}
interface TourQueryParams extends PageQueryParams<TourFilter> {
    GroupId: string
}

export const TourStore = signalStore(
    withFeature((store, tourRepo = inject(TourRepo) )=> withPagination({
        initState: TourInitState, entityConvert: tourRepo.TourEntityConverter, pageEntityConfig: TourEntityCfg
        , repoLoader: (queryParams: TourQueryParams) => tourRepo.loadTours(queryParams.GroupId,queryParams.PageNumber, queryParams.PageSize, queryParams.Sorts
            , queryParams.Filter.TourId, queryParams.Filter.Name, queryParams.Filter.Status, queryParams.Filter.CreatedFrom, queryParams.Filter.CreatedTo )
    })),
    withComputed((store,  groupStore = inject(GroupStore) )=> ({
            TourQueryParams: computed<TourQueryParams | null>(()=> groupStore.selectedEntity()
                ? {GroupId: groupStore.selectedEntity()?.id ?? '', PageNumber: store.PageNumber(),PageSize: store.PageSize(), Sorts: store.Sorts(), Filter: store.Filter() }
                : null )
        })
    ),
    withMethods((store) => ({

    })),
    withHooks({
        onInit: (store)=> {
            store.loadPage(store.TourQueryParams)
        }
    })
)
