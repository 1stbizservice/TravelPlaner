import { Service } from "@angular/core";
import {CalculatePageFirstIndex, CalculatePageLastIndex} from "../../../../../utils/helpers/pages";
import {isEqual, isEqualWith} from 'lodash'
/**Record<string, T>: key =  entity id value, T = whatever but must have id: string**/
export interface DraftSlice<T extends {id: string}> {
    added: Record<string, T>, updated: Record<string, T>,  deleted: Array<string>
}
export const emptyDraft = <T extends { id: string }>(): DraftSlice<T> =>
    ({ added: {}, updated: {}, deleted: new Array<string>() });

@Service()
export class DraftSliceService {
    addTo<T extends {id: string}>(source: DraftSlice<T>, value: T)  {
        return { ...source, added: { ...source.added, [value.id]: value } };
    }
    updateIn<T extends { id: string }>(
        source: DraftSlice<T>, patch: Partial<T> & { id: string }
    ): DraftSlice<T> {
        if (source.added[patch.id]) // editing a new entity: fold into added
            return { ...source, added: { ...source.added, [patch.id]: { ...source.added[patch.id], ...patch } } };
        return { ...source, updated: { ...source.updated, [patch.id]: { ...source.updated[patch.id], ...patch } } };
    }
    upsertManyIn<T extends { id: string }>(
        source: DraftSlice<T>, patches: T[], base: T[]
    ) :  DraftSlice<T> {
        const added   = { ...source.added };
        const updated = { ...source.updated };
        const deleted = new Set(source.deleted);

        const baseKeysSet = new Set(base.map(r=> r.id));
        patches.forEach(p=> {
            if (baseKeysSet.has(p.id)) {
                if (isEqual(p, updated[p.id])) {
                    delete updated[p.id];
                    return;
                }
                updated[p.id] = p;
                deleted.delete(p.id);
                return;
            }
            added[p.id] = p;
        });
        return {...source, added, updated, deleted: [...deleted]};
    }
    removeFrom<T  extends { id: string }>(source: DraftSlice<T>, id: string) : DraftSlice<T> {
        if (source.added[id]) {
            const {[id]: _, ...added} = source.added;
            return {...source, added};
        }
        const {[id]: _, ...updated} = source.updated;
        let deleted = new Set(source.deleted).union(new Set([id]))
        return {...source, updated, deleted: [...deleted]}
    }
    removeManyFrom<T extends { id: string }>(
        source: DraftSlice<T>,
        ids: ReadonlySet<string>
    ): DraftSlice<T> {
        if (ids.size === 0) return source;       // no change, keep same reference

        const added = { ...source.added };         // copy once each: O(n)
        const updated = { ...source.updated };
        const deleted =  new Set(source.deleted);

        for (const id of ids) {                    // O(k)
            if (id in added) {
                delete added[id];                      // never existed in base, so nothing to mark deleted
            }
            else  {
                delete updated[id];
                deleted.add(id);
            }

        }
        return { added, updated, deleted: [...deleted] };
    }

    merge<T  extends { id: string }>(source:  DraftSlice<T>, base: T[]) {
        return base.filter(x=> !source.deleted.includes(x.id))
            .map(x=> source.updated[x.id] ? {...x, ...source.updated[x.id]} : x)
            .concat(Object.values(source.added))
    }
    mergeGroup<T  extends { id: string }>(source:  Record<string, DraftSlice<T>>, base: Record<string, Record<string, T>>,) {
        const result = {...base};
        for (const id in source) {
            const changed = {...(base[id] ?? {})};
            const draft = source[id];
            for(const e in draft.added) changed[e] = draft.added[e];
            for(const e in draft.updated) changed[e] = draft.updated[e];
            for(const e of draft.deleted) delete changed[e];
            result[id] = changed;
        }
        return result;
    }
    page<T  extends { id: string }>(merged: T[], pageNumber: number, pageSize: number) {
        const start = CalculatePageFirstIndex(pageNumber, pageSize);
        const end = CalculatePageLastIndex(pageNumber, pageSize);
        return merged.slice(start, end);
    }

}

