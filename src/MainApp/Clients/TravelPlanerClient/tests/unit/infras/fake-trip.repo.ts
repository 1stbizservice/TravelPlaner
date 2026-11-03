import {TripRepo} from "../../../src/app/pages/tour/cldomain/trip.repo";
import {Observable, of} from "rxjs";
import {PageDto} from "../../../src/app/pages/tour/cldomain/contracts";
import {RoomDto, TripDto} from "../../../src/app/api/generated-client";

export class FakeTripRepo extends TripRepo {
    loadRooms(tripId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], roomId?: string, roomName?: string): Observable<PageDto<RoomDto>> {
        return of();
    }

    loadTrips(tourId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], location?: string, dateFrom?: Date, dateTo?: Date): Observable<PageDto<TripDto>> {
        return of();
    }

}
