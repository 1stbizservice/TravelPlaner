import {Observable, throwError} from "rxjs";

/**
 * Paging rules the real API enforces — mirror of the backend validators. Keep in sync when they change:
 *  - standard: QueryPageValidator (Tp.Cqrs.Common/queries/PageQuery.cs) — groups, members, tours, trips
 *  - rooms:    GetRoomQueryValidator (GetRoomQuery.cs) — PageSize <= 500 only, no QueryPageValidator
 */
export const PAGE_RULES = {
    standard: {minPage: 1, maxPage: 100, minSize: 10, maxSize: 100},
    rooms:    {minPage: 1, maxPage: Number.MAX_SAFE_INTEGER, minSize: 1, maxSize: 500},
} as const;

export type PageRule = (typeof PAGE_RULES)[keyof typeof PAGE_RULES];

/** Returns a 400-like error observable when the request breaks the API's paging contract, otherwise null. */
export function rejectInvalidPage(rule: PageRule, pageNumber: number, pageSize: number): Observable<never> | null {
    const ok = Number.isInteger(pageNumber) && Number.isInteger(pageSize)
        && pageNumber >= rule.minPage && pageNumber <= rule.maxPage
        && pageSize >= rule.minSize && pageSize <= rule.maxSize;
    return ok ? null : throwError(() => ({
        status: 400,
        message: `Invalid paging: pageNumber=${pageNumber}, pageSize=${pageSize}`,
    }));
}
