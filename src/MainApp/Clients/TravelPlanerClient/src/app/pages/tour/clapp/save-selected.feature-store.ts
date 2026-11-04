import {PageState} from "./pager.feature-store";
import {SelectionId} from "./shared/selection/selection-service";
import {patchState, signalStoreFeature, type, withComputed, withHooks, withMethods} from "@ngrx/signals";
import {EntityId} from "@ngrx/signals/entities";
import {DestroyRef, inject, Signal} from "@angular/core";

export function withSaveSelected(storeName: string, selectedEntityId : Signal<EntityId | null>,   set: (next: EntityId) => void ) {
    const key = `selected${storeName}Id`;

    const save = () => {
        const id = selectedEntityId();
        if (id) {
            localStorage.setItem(key, id.toString())
        }
    }
    return signalStoreFeature(
        withHooks({
            onInit: store => {
                const selectedId = localStorage.getItem(key);
                if (selectedId) {
                    set(selectedId)
                }

                window.addEventListener('pagehide', save)
                inject(DestroyRef).onDestroy(()=> window.removeEventListener('pagehide', save))
            },
            onDestroy: store => {
                save()
            }
        })

    )
}
