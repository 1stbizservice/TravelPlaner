import {SelectionId, SelectionService} from "./shared/selection/selection-service";
import {computed, inject, Signal} from "@angular/core";
import {patchState, signalStoreFeature, type, withComputed, withMethods} from "@ngrx/signals";

export function withSelection(
    selectableIds: Signal<Set<SelectionId>>, scopedSelectableIds: Signal<Set<SelectionId>>,
    selected: Signal<Set<SelectionId>>,
    set: (next: Set<SelectionId>) => void,
) {
    const selectionService = inject(SelectionService);
    return signalStoreFeature(

        withComputed((store)=> ({
            effectiveSelected: computed(()=> {
                return new Set(selected().intersection(selectableIds()))
            }),
        })),
        withComputed((store)=> ({
            scopedAllSelected: computed(()=> selectionService.getSelectedState(store.effectiveSelected(), scopedSelectableIds()) === 'all')
        })),

        withMethods((store=> {
            // function patchSelected(fn: (selected: ReadonlySet<SelectionId>)=> Set<SelectionId>) {
            //     console.log(store.effectiveSelected())
            //     patchState(store, (state)=> ({
            //         ...state, selected: fn(store.effectiveSelected())
            //     }))
            // }
            const s = selected();
            return {
                toggleRow: (id: SelectionId) => {
                    set(selectionService.toggleOne(s, id))
                },
                togglePage: () => {
                    set(selectionService.toggleScope(s, scopedSelectableIds()))
                },
                clearSelection: () => {
                    set(new Set<SelectionId>())
                },
                toggleBatch: (ids: ReadonlySet<string>) => {
                    set(selectionService.toggleScope(s, ids))
                },
                updateRange: (ids: ReadonlySet<string>, isSelected: boolean) => {
                    set(selectionService.updateRange(s, ids, isSelected))
                }
             }
        }))
    )
}
