import {inject} from "@angular/core";
import {Observable, of} from "rxjs";
import {TripRepo} from "../../../src/app/pages/tour/cldomain/trip.repo";
import {PageDto} from "../../../src/app/pages/tour/cldomain/contracts";
import {RoomDto, TripAllocSummaryDto, TripDto} from "../../../src/app/api/generated-client";
import {containsIgnoreCase, SeedRoom, SeedTrip, toPage} from "./fixtures/tour-fixture";
import {FakeTourWorld, sortByTerm} from "./fixtures/fake-tour-world";
import {PAGE_RULES, rejectInvalidPage} from "./api-contracts";

export class FakeTripRepo extends TripRepo {
    private readonly world = inject(FakeTourWorld);

    /** Group-scoped like the API: a tour from another group returns an empty page (query filter), not someone else's trips. */
    loadTrips(tourId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], location?: string, dateFrom?: Date, dateTo?: Date): Observable<PageDto<TripDto>> {
        const invalid = rejectInvalidPage(PAGE_RULES.standard, pageNumber, pageSize);
        if (invalid) return invalid;
        const rows = this.world.groupIdOfTour(tourId) !== groupId ? [] : this.world.tripsOfTour(tourId)
            .filter(t => containsIgnoreCase(t.location, location))
            .filter(t => !dateFrom || t.dateFrom >= dateFrom)
            .filter(t => !dateTo || t.dateTo <= dateTo);

        const sorted = sortByTerm(rows, sorts, {dateFrom: t => t.dateFrom, dateTo: t => t.dateTo});
        const page = toPage(sorted, pageNumber, pageSize);
        return of({...page, payload: page.payload.map(t => this.toTripDto(t))});
    }

    loadRooms(tripId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], roomId?: string, roomName?: string): Observable<PageDto<RoomDto>> {
        const invalid = rejectInvalidPage(PAGE_RULES.standard, pageNumber, pageSize);
        if (invalid) return invalid;
        const rows = this.world.groupIdOfTrip(tripId) !== groupId ? [] : this.world.roomsOfTrip(tripId)
            .filter(r => !roomId || r.id === roomId)
            .filter(r => containsIgnoreCase(r.name, roomName));

        const sorted = sortByTerm(rows, sorts, {Name: r => r.name, MemberCount: r => r.memberIds.length});
        const page = toPage(sorted, pageNumber, pageSize);
        console.log(`load rooms page ${pageNumber} with size ${pageSize} get payload ${page.payload.length} and total ${page.total}`)

        return of({...page, payload: page.payload.map(r => this.toRoomDto(r))});
    }

    private toTripDto(t: SeedTrip): TripDto {
        const rooms = this.world.roomsOfTrip(t.id);
        const memberCount = new Set(rooms.flatMap(r => r.memberIds)).size;
        return new TripDto({
            id: t.id, location: t.location, dateFrom: new Date(t.dateFrom), dateTo: new Date(t.dateTo),
            allocs: new TripAllocSummaryDto({tripId: t.id, roomCount: rooms.length, memberCount}),
        });
    }

    private toRoomDto(r: SeedRoom): RoomDto {
        return new RoomDto({id: r.id, name: r.name, memberIds: [...r.memberIds]}); // copy: never hand out the seed array
    }
}
