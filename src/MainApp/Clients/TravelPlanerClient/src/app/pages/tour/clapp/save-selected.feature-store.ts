import {PageState} from "./pager.feature-store";
import {SelectionId} from "./shared/selection/selection-service";
import {patchState, signalStoreFeature, type, withComputed, withHooks, withMethods} from "@ngrx/signals";
import {EntityId} from "@ngrx/signals/entities";
import {DestroyRef, inject} from "@angular/core";

export function withSaveSelected(storeName: string) {
    return signalStoreFeature(
        type<{state : {
                selectedEntityId: EntityId | null
            }}>(),
        withHooks({
            onInit: store => {
                const key = `selected${storeName}Id`;
                const selectedId = localStorage.getItem(key);
                if (selectedId) {
                    patchState(store, {selectedEntityId: selectedId})
                }
                const save = () => {
                    const storedGroupId = store.selectedEntityId();
                    if (storedGroupId) {
                        localStorage.setItem(key, storedGroupId.toString())
                    }
                }
                window.addEventListener('pagehide', save)
                inject(DestroyRef).onDestroy(()=> window.removeEventListener('pagehide', save))
            }
        })

    )
}
