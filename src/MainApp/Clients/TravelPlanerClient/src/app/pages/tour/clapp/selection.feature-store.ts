import {SelectionId, SelectionService} from "../../../services/selection-service";
import {computed, inject, Signal} from "@angular/core";
import {patchState, signalStoreFeature, type, withComputed, withMethods} from "@ngrx/signals";

export function WithSelection(
    selectableIds: Signal<Set<SelectionId>>, scopedSelectableIds: Signal<Set<SelectionId>>
) {
    const selectionService = inject(SelectionService);
    return signalStoreFeature(
        type<{state : {
                selected: Set<SelectionId>
            }}>(),
        withComputed((store)=> ({
            effectiveSelected: computed(()=> new Set(store.selected().intersection(selectableIds()))),
        })),
        withComputed((store)=> ({
            scopedAllSelected: computed(()=> selectionService.getSelectedState(store.effectiveSelected(), scopedSelectableIds()) === 'all')
        })),

        withMethods((store=> {
            function patchSelected(fn: (selected: ReadonlySet<SelectionId>)=> Set<SelectionId>) {
                patchState(store, (state)=> ({
                    ...state, selected: fn(store.effectiveSelected())
                }))
            }
            return {
                toggleRow: (id: SelectionId) => {
                    patchSelected(s=> selectionService.toggleOne(s, id))
                },
                togglePage: () => {
                    patchSelected(s => selectionService.toggleScope(s, scopedSelectableIds()))
                },
                clearSelection: () => {
                    patchSelected(s => new Set<SelectionId>())
                }
            }
        }))
    )
}
