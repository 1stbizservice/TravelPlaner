import {patchState, signalStoreFeature, type, withComputed, withMethods} from "@ngrx/signals";
import {computed} from "@angular/core";
import {CalculateNextPage, CalculatePreviousPage, CalculateTotalPages} from "../../../utils/helpers/pages";
import {distinctUntilChanged, filter, Observable, of, pipe, switchMap, tap} from "rxjs";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {EntityId, SelectEntityId, setAllEntities, withEntities} from "@ngrx/signals/entities";
import {tapResponse} from "@ngrx/operators";
import {EntityConvert, PageDto} from "../cldomain/contracts";
import {isEqual} from "lodash";

export interface SelectedEntityState  {
    selectedEntityId: EntityId | null;
}
export interface PageState<TFilter extends  Object> extends  SelectedEntityState {
    PageNumber: number, PageSize: number, TotalRecords: number,  Loading: boolean, Errors: string, Filter: TFilter, Sorts: string[], Saving: boolean
}
export const DefaultInitPageState : PageState<{}> =  {
    PageNumber: 1, PageSize: 50, TotalRecords: 0, Loading: true, Errors: '', Filter: {}, Sorts: [], selectedEntityId: null, Saving: false
}
export interface PageQueryParams<TFilter extends  Object>  {
    PageNumber: number, PageSize: number,  Filter: TFilter, Sorts: string[]
}

export type PageEntityConfig<TEntity> = {
    entity: TEntity, name: string, selectId: SelectEntityId<NoInfer<TEntity>>
}

export  interface  withPaginationParams< TEntity extends { id: string } , TFilter extends  Object, EntityDto, TQueryParams extends  PageQueryParams<TFilter>>  {
    repoLoader: (params: TQueryParams) => Observable<PageDto<EntityDto>>,  entityConvert: EntityConvert<TEntity, EntityDto>, pageEntityConfig: PageEntityConfig<TEntity>

}

export function withPagination<TState extends PageState<TFilter>, TEntity extends { id: string }, TFilter extends  Object, EntityDto, TQueryParams extends  PageQueryParams<TFilter>>(
    {
        repoLoader, entityConvert, pageEntityConfig
    }:withPaginationParams<TEntity, TFilter, EntityDto, TQueryParams>
) {
    return signalStoreFeature(
        type<{ state: PageState<TFilter> }>(),
        withEntities<TEntity>(pageEntityConfig),

        withComputed((store, entityMap = store.entityMap, selectedEntityId = store.selectedEntityId )=> ({
            TotalPages: computed(()=> CalculateTotalPages(store.PageSize(), store.TotalRecords())),
            IsPending: computed(()=> store.Loading()),
            IsFulfilled: computed(()=> !store.Loading() && store.Errors() === '' ),
            IsError: computed(()=> !store.Loading() && store.Errors() !== ''),
            selectedEntity: computed<TEntity | null>(()=> {
                const selectedId = store.selectedEntityId();
                if (!selectedId) return  null;
                return entityMap()[selectedId] ?? null
            })
        })),
        withMethods((store)=> ({
            nextPage: () => {patchState(store, {PageNumber: CalculateNextPage(store.PageNumber(), store.TotalPages())})},
            previousPage: () => {patchState(store, {PageNumber: CalculatePreviousPage(store.PageNumber(), store.TotalPages())})},
            toPage: (pageNumber: number) => {patchState(store, {PageNumber: pageNumber})},
            setPageSize: (pageSize: number) => {patchState(store, {PageSize: pageSize})},
            loadPage: rxMethod<TQueryParams| null>(
                pipe(
                    filter((p) => p !== null ),
                    distinctUntilChanged(isEqual),
                    tap(()=> patchState(store, {Loading: true})),

                    switchMap((p: TQueryParams)=> {
                        if (p.PageNumber === -1)
                        {
                            patchState(store, {PageNumber: 1});
                            return of(null);
                        }
                        console.log(`loading page ${p}`);

                        return repoLoader(p).pipe(
                            tapResponse({
                                next: (pageDto)=> {
                                    let entities = pageDto.payload.map<TEntity>(entityConvert);
                                    patchState(store, {TotalRecords: pageDto.total, Errors: ''}, setAllEntities<TEntity>(entities, pageEntityConfig));
                                    if (!store.entityMap()[store.selectedEntityId() ?? '']) {
                                        patchState(store, {selectedEntityId: null})
                                    }
                                },
                                error: (error) => patchState(store, {
                                    Errors: `cannot-load-${pageEntityConfig.name}`,

                                }),
                                finalize: ()=> {patchState(store, {Loading: false})}
                            })
                        )
                    })
                )
            ),
            setFilter: (filter: Partial<TFilter>) => patchState(store, (state)=> ({Filter: {...state.Filter, ...filter}, PageNumber: 1})),
            setSorts: (sorts: string[]) => patchState(store, (state=> ({Sorts: sorts, PageNumber: 1}))),
            setSelectedEntityId: (id: string) => patchState(store, {selectedEntityId: id})
        })),

    )
}

