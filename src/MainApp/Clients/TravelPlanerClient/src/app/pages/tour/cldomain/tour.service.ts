import {Room, Tour, Trip} from "./tour.model";
import {byProp} from "../../../utils/helpers/sort";
import {AppMemberRole} from "../../../api/generated-client";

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


export interface ParsedMember {
   name: string;
   role: AppMemberRole;
}

export interface ParsePastedMembersOptions {
   /** Role applied when a line carries no role cell. */
   defaultRole: AppMemberRole;
   /** Names already in the grid — matched case-insensitively so re-pasting is safe. */
   existingNames?: Iterable<string>;
   /** Set false to keep a leading "Name / Role" row as a member. */
   skipHeader?: boolean;
}

export interface ParsePastedMembersResult {
   /** Members handed to the callback. */
   added: number;
   /** Lines dropped because the name already existed (in the grid or earlier in the paste). */
   duplicates: number;
   /** True when the first content line was recognised as a column header and skipped. */
   headerSkipped: boolean;
}

const LINE_SPLIT = /[\n;]+/;
const CELL_SPLIT = /[,\t]/;
const HEADER_NAME = /^(name|names|member|member name|full name|username|user|person|participant)$/;
const HEADER_ROLE = /^(role|member role|type|permission|access)$/;

function toCells(line: string): string[] {
   return line.trim().split(CELL_SPLIT).map(cell => cell.trim());
}

/** A line is a header when its first cell names the name column, or its second cell names the role column. */
function looksLikeHeader(cells: string[]): boolean {
   const first = (cells[0] ?? '').toLowerCase();
   const second = (cells[1] ?? '').toLowerCase();
   return HEADER_NAME.test(first) || (!!first && HEADER_ROLE.test(second));
}

function toRole(cell: string | undefined, fallback: AppMemberRole): AppMemberRole {
   if (!cell) return fallback;
   return cell.toLowerCase().startsWith('org') ? AppMemberRole.PRIMARY : AppMemberRole.PARTICIPANT;
}

/**
 * Parses pasted member text and emits one member per accepted line.
 *
 * Accepts newline- or semicolon-separated lines, comma- or tab-separated cells,
 * so a straight paste out of Excel / Google Sheets works unchanged:
 *
 *   minh<TAB>organizer
 *   minh 1<TAB>
 *   minh 2
 *
 * Nothing is stored on the caller's behalf — every accepted member goes to `emit`.
 */
export function parsePastedMembers(
    text: string,
    options: ParsePastedMembersOptions,
    emit: (member: ParsedMember) => void,
): ParsePastedMembersResult {
   const { defaultRole, existingNames = [], skipHeader = true } = options;

   const seen = new Set<string>();
   for (const name of existingNames) {
      const key = name.trim().toLowerCase();
      if (key) seen.add(key);
   }

   let added = 0;
   let duplicates = 0;
   let headerSkipped = false;
   let isFirstContentLine = true;

   for (const line of (text ?? '').split(LINE_SPLIT)) {
      const cells = toCells(line);
      const name = cells[0];
      if (!name) continue;

      if (isFirstContentLine) {
         isFirstContentLine = false;
         if (skipHeader && looksLikeHeader(cells)) {
            headerSkipped = true;
            continue;
         }
      }

      const key = name.toLowerCase();
      if (seen.has(key)) {
         duplicates++;
         continue;
      }
      seen.add(key);

      emit({ name, role: toRole(cells[1], defaultRole) });
      added++;
   }

   return { added, duplicates, headerSkipped };
}

export function withMemberMoves(current: Room[], incoming: Room[]): Room[] {
   const incomingIds = new Set(incoming.map(r => r.id));
   const claimed = new Set(incoming.flatMap(r => [...r.memberIds]));

   const victims = current
       .filter(r => !incomingIds.has(r.id))
       .filter(r => [...r.memberIds].some(m => claimed.has(m)))
       .map(r => ({ ...r, memberIds: new Set([...r.memberIds].filter(m => !claimed.has(m)) ) }));

   return [...incoming, ...victims];   // empty victims are kept; the save check will flag them later
}

