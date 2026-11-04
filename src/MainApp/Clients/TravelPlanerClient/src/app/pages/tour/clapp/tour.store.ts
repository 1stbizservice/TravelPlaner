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

import {computed, inject, Injectable} from "@angular/core";

import {
    DefaultInitPageState,
    PageEntityConfig,
    PageQueryParams,
    PageState,
    withPagination
} from "./pager.feature-store";
import {GroupStore} from "./group.store";
import {
    ETourDto,
    TourFilter,
    ApiTourRepo,
    TourSortCategory,
    TourStat,
    TourRepo
} from "../cldomain/tour.repo";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {distinctUntilChanged, filter, pipe, switchMap, tap} from "rxjs";
import {tapResponse} from "@ngrx/operators";
import {withSaveSelected} from "./save-selected.feature-store";



export const TourEntityCfg : PageEntityConfig<Tour> =  {entity: type<Tour>(), name: 'Tour', selectId: (e)=> e.id};

export interface TourState extends PageState<TourFilter>{
    Stat: TourStat | null
}
const TourInitState :TourState  = {
    ...DefaultInitPageState, Sorts: [TourSortCategory.Name], Filter: { Status: undefined, Name: undefined, CreatedFrom: undefined, CreatedTo: undefined}
    , Stat: null
}
interface TourQueryParams extends PageQueryParams<TourFilter> {
    GroupId: string
}
@Injectable()
export class TourStore extends signalStore(
    withState(TourInitState),
    withFeature((store, tourRepo = inject(TourRepo) )=> withPagination({
         entityConvert: tourRepo.TourEntityConverter, pageEntityConfig: TourEntityCfg
        , repoLoader: (queryParams: TourQueryParams) => tourRepo.loadTours(queryParams.GroupId,queryParams.PageSize, queryParams.PageNumber, queryParams.Sorts
            , undefined, queryParams.Filter.Name, queryParams.Filter.Status, queryParams.Filter.CreatedFrom, queryParams.Filter.CreatedTo )
    })),
    withFeature(store=>
        withSaveSelected('tour', store.selectedEntityId, (selectedId)=> patchState(store, {selectedEntityId: selectedId}))
    ),

    withComputed((store,  groupStore = inject(GroupStore) )=> ({
            TourQueryParams: computed<TourQueryParams | null>(()=> (groupStore.selectedEntityId() ?? '').toString() !== ''
                ? {GroupId: (groupStore.selectedEntityId() ?? '').toString(), PageNumber: store.PageNumber(),PageSize: store.PageSize(), Sorts: store.Sorts(), Filter: store.Filter() }
                : null ),
            GroupId: computed<string>(() => (groupStore.selectedEntityId() ?? '').toString())
        })
    ),
    withMethods((store, tourRepo = inject(TourRepo), ) => ({
        loadTourStat: rxMethod<string>(pipe(
            filter(groupId => groupId !== ''),
            distinctUntilChanged(),
            tap(_=> patchState(store, {Loading: true})),
            switchMap(groupId => tourRepo.LoadTourStat(groupId).pipe(
                tapResponse({
                    next: (stat) => patchState(store, {Stat : stat}),
                    error: error =>  patchState(store, {Errors: 'cannot-load-tour-stat'}),
                    finalize: () =>  patchState(store, {Loading: false})
                })
            ))
        ))
    })),
    withHooks({
        onInit: (store)=> {
            store.loadPage(store.TourQueryParams);
            void store.loadTourStat(store.GroupId);
        }
    })
){}
