import { Service } from "@angular/core";

export type SelectedState = 'none' | 'some' | 'all';
export type SelectionId = string;
@Service()
export class SelectionService {
    getSelectedState(selected : ReadonlySet<SelectionId>,scope: ReadonlySet<SelectionId> ) : SelectedState {
        if (scope.size === 0) return 'none'
        const intersect = scope.intersection(selected).size;
        return intersect === 0 ? 'none' : (intersect === scope.size ? 'all' : 'some')
    };
    toggleOne(selected: ReadonlySet<SelectionId>, id: SelectionId) : Set<SelectionId>  {
        return selected.has(id) ? selected.difference(new Set<SelectionId>([id])) : selected.union(new Set<SelectionId>([id]))
    };
    toggleScope(selected: ReadonlySet<SelectionId>, scope: ReadonlySet<SelectionId>) : Set<SelectionId> {
        return this.getSelectedState(selected, scope) === 'all' ? selected.difference(scope) : selected.union(scope)
    };
    updateRange(selected: ReadonlySet<SelectionId>, scope: ReadonlySet<SelectionId>, state: boolean) : Set<SelectionId> {
        const result =  state ? selected.union(scope) : selected.difference(scope);
        return  result;
    }
}
