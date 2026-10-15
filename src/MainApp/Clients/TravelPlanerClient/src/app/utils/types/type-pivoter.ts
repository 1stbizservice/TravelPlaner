import {filterBool, filterDate, filterNum, filterStr, FilterValue} from "../../pages/tour/cldomain/tour.service";

export enum Filterable {String, Number, Boolean, Date, Enum}
export type FilterType<T> =
    [T] extends [string] ? Filterable.String :
        [T] extends [number] ? Filterable.Number :
            [T] extends [boolean] ? Filterable.Boolean :
                [T] extends [Date] ? Filterable.Date :
                    [T] extends [Record<string, string>] ? Filterable.Enum : unknown;


export type FilterField<T> = {
    [K in keyof Required<T>]: {
        type: FilterType<NonNullable<T[K]>>, name: string, options?: readonly { value: string | number; name: string }[];
    }
}


type TsType<F> =
    F extends { type: Filterable.Enum; options: readonly { value: infer V }[] } ? V :
        F extends { type: Filterable.String }  ? string  :
            F extends { type: Filterable.Number }  ? number  :
                F extends { type: Filterable.Boolean } ? boolean :
                    F extends { type: Filterable.Date }    ? Date    :
                        never;

export type FilterFrom<M> = { [K in keyof M]?: TsType<M[K]> };
export type FilterableFieldDef = {type:Filterable, name: string,  options?: readonly { value: string | number; name: string }[] }

export function enumOptions<E extends Record<string, string | number>>(
    e: E,
    labels: Partial<Record<E[keyof E], string>> = {}
): readonly { value: E[keyof E]; name: string }[] {
    return Object.entries(e)
        .filter(([k]) => isNaN(Number(k)))   // numeric enums have reverse mappings
        .map(([k, v]) => ({
            value: v as E[keyof E],
            name: labels[v as E[keyof E]] ?? k,
        }));
}

export type SortOption<E> = {
    [K in keyof E]: { key: E[K]; name: `sortBy${K & string}` }
}[keyof E];

export function sortOptions<E extends Record<string, string | number>>(
    e: E
): SortOption<E>[] {
    return Object.entries(e)
        .filter(([k]) => isNaN(Number(k)))
        .map(([k, v]) => ({ key: v, name: `sortBy${k}` })) as SortOption<E>[];
}

const parsers :  Record<Filterable, (v: FilterValue) => unknown> = {
    [Filterable.String]: filterStr,
    [Filterable.Number]: filterNum,
    [Filterable.Boolean]: filterBool,
    [Filterable.Date]: filterDate,
    [Filterable.Enum]: filterStr,
} ;

type t = FilterableFieldDef['type'];

export function buildFilter<M extends Record<string, FilterableFieldDef>>(
    fields: M,
    raw: Record<string, FilterValue>,
): FilterFrom<M> {
    return Object.fromEntries(
        Object.entries(fields).map(([name, f]) => [name, parsers[f.type](raw[name])]),
    ) as FilterFrom<M>;
}


export function getEnumKeys<T extends object>(enumObj: T): (keyof T)[] {
    return Object.keys(enumObj).filter(key => isNaN(Number(key))) as (keyof T)[];
}
