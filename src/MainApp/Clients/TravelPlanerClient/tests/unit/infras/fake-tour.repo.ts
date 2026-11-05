import {inject} from "@angular/core";
import {Observable, of} from "rxjs";
import {ETourDto, TourRepo} from "../../../src/app/pages/tour/cldomain/tour.repo";
import {EntityConvert, PageDto} from "../../../src/app/pages/tour/cldomain/contracts";
import {Tour} from "../../../src/app/pages/tour/cldomain/tour.model";
import {TourDto, TourStatDto, TourStatus} from "../../../src/app/api/generated-client";
import {containsIgnoreCase, toPage} from "./fixtures/tour-fixture";
import {FakeTourWorld, sortByTerm} from "./fixtures/fake-tour-world";
import {PAGE_RULES, rejectInvalidPage} from "./api-contracts";

const DAY_MS = 24 * 60 * 60 * 1000;

export class FakeTourRepo implements TourRepo {
    private readonly world = inject(FakeTourWorld);

    // Same as ApiTourRepo. Consider moving it into the abstract TourRepo (like TripRepo/GroupRepo do) to avoid this copy.
    TourEntityConverter: EntityConvert<Tour, ETourDto> = (pl: ETourDto) => ({id: pl.id, name: pl.name, status: pl.status, createdAt: pl.createdAt, trips: pl.trips, firstDateFrom: pl.firstDateFrom, lastDateTo: pl.lastDateTo})

    loadTours(groupId: string, pageSize: number, pageNumber: number, sorts: string[], tourId?: string, name?: string, status?: string, createdFrom?: Date, createdTo?: Date): Observable<PageDto<TourDto>> {
        const invalid = rejectInvalidPage(PAGE_RULES.standard, pageNumber, pageSize);
        if (invalid) return invalid;
        const rows = this.world.data.tours
            .filter(t => t.groupId === groupId)
            .filter(t => !tourId || t.id === tourId)
            .filter(t => containsIgnoreCase(t.name, name))
            .filter(t => !status || t.status === status)
            .filter(t => !createdFrom || t.createdAt >= createdFrom)
            .filter(t => !createdTo || t.createdAt.getTime() < createdTo.getTime() + DAY_MS); // inclusive "to" day (TP-30)

        const sorted = sortByTerm(rows, sorts, {name: t => t.name, createdAt: t => t.createdAt});
        const page = toPage(sorted, pageNumber, pageSize);
        return of({...page, payload: page.payload.map(t => this.toDto(t.id))});
    }

    LoadTourStat(groupId: string): Observable<TourStatDto> {
        const tours = this.world.data.tours.filter(t => t.groupId === groupId);
        const count = (s: TourStatus) => tours.filter(t => t.status === s).length;
        const lastAdded = tours.length ? new Date(Math.max(...tours.map(t => t.createdAt.getTime()))) : undefined;
        return of(new TourStatDto({
            total: tours.length,
            planning: count(TourStatus.Planning),
            onGoing: count(TourStatus.OnGoing),
            archived: count(TourStatus.Archived),
            lastAdded,
        }));
    }

    private toDto(tourId: string): TourDto {
        const t = this.world.data.tours.find(x => x.id === tourId)!;
        const trips = this.world.tripsOfTour(t.id);
        const min = (ds: Date[]) => ds.length ? new Date(Math.min(...ds.map(x => x.getTime()))) : undefined;
        const max = (ds: Date[]) => ds.length ? new Date(Math.max(...ds.map(x => x.getTime()))) : undefined;
        return new TourDto({
            id: t.id, imageUrl: '', name: t.name, status: t.status, createdAt: new Date(t.createdAt),
            trips: trips.length,
            firstDateFrom: min(trips.map(x => x.dateFrom)),
            lastDateTo: max(trips.map(x => x.dateTo)),
        });
    }
}
