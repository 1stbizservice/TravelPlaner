export function CalculateTotalPages(PageSize: number, TotalRecords: number) : number {
    return Math.ceil(TotalRecords / PageSize);
}
export  function CalculateNextPage(CurrentPageNumber: number, TotalPages: number ) :number {
    return Math.min(CurrentPageNumber+1, TotalPages);
}
export  function CalculatePreviousPage(CurrentPageNumber: number, TotalPages: number) : number {
   return Math.max(CurrentPageNumber-1, TotalPages);
}
