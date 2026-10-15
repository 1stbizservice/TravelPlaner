export function CalculateTotalPages(PageSize: number, TotalRecords: number) : number {
    return Math.ceil(TotalRecords / PageSize);
}
export  function CalculateNextPage(CurrentPageNumber: number, TotalPages: number ) :number {
    return Math.min(CurrentPageNumber+1, TotalPages);
}
export  function CalculatePreviousPage(CurrentPageNumber: number, TotalPages: number) : number {
   return Math.max(CurrentPageNumber-1, 1);
}
export function CalculatePageFirstIndex(PageNumber: number, PageSize: number) : number {
    //PageNumber = 1 based
    return Math.max(PageNumber-1, 0)*PageSize;
}
export function CalculatePageLastIndex(PageNumber: number, PageSize: number) : number {
    //PageNumber = 1 based
    return (PageNumber)*PageSize;
}
