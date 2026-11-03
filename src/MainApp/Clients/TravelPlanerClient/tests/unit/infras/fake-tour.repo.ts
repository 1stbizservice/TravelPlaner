import {ETourDto, TourRepo} from "../../../src/app/pages/tour/cldomain/tour.repo";
import {EntityConvert, PageDto} from "../../../src/app/pages/tour/cldomain/contracts";
import {Tour} from "../../../src/app/pages/tour/cldomain/tour.model";
import {Observable, of} from "rxjs";
import {TourDto, TourStatDto} from "../../../src/app/api/generated-client";

export  class FakeTourRepo implements TourRepo {
    TourEntityConverter: EntityConvert<Tour, ETourDto> = (pl: ETourDto) => ({id: pl.id, name: pl.name, status: pl.status, createdAt: pl.createdAt, trips: pl.trips, firstDateFrom: pl.firstDateFrom, lastDateTo: pl.lastDateTo})

    LoadTourStat(groupId: string): Observable<TourStatDto> {
        return of();
    }

    loadTours(groupId: string, pageSize: number, pageNumber: number, sorts: string[], tourId?: string, name?: string, status?: string, createdFrom?: Date, createdTo?: Date): Observable<PageDto<TourDto>> {
        return of();
    }

}
