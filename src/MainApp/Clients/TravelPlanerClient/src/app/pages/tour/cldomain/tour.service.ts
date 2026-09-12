import {Tour, Trip} from "./tour.model";
import {byProp} from "../../../utils/helpers/sort";

export const sortTripsByLocation = (trips: Trip[], asc: boolean = true ) =>
    [...trips].sort(byProp('location', asc ? 1 : -1 ))
export const sortTripsByDate = (trips: Trip[], asc: boolean = true ) =>
    [...trips].sort(byProp('dateFrom', asc ? 1 : -1 ))
export const sortToursByStatus = (tours: Tour[], asc: boolean = true) =>
    [...tours].sort(byProp('status',  asc ? 1 : -1 ))

export type FilterValue = string | Date | number | null | boolean ;
export const filterBool = (v: FilterValue) : boolean | undefined =>
    typeof v === 'boolean' ? v : undefined

export const filterStr = (v: FilterValue) : string | undefined =>
    typeof v === 'string' && v.trim() !== '' ? v.trim() : undefined;

export const filterNum = (v: FilterValue) =>
    typeof v === 'number' && !Number.isNaN(v) ? v : undefined;

export const filterDate = (v: FilterValue) =>
    v instanceof Date ? (v) : undefined;   // yyyy-MM-dd, not toISOString

export function filterStatus<TStatus extends  Record<string, string | number>>(v: FilterValue, StatusType: TStatus) :  string | undefined {
   let vStr = filterStr(v);
   if (!vStr) return  undefined;
   return Object.values(StatusType).includes(vStr) ? vStr : undefined
}


