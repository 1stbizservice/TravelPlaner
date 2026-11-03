import {Observable} from "rxjs";
import {Room, Tour, TourStatus, Trip} from "./tour.model";
import {RoomDto, TourClient, TourDto, TourStatDto, TripAllocSummaryDto, TripDto} from "../../../api/generated-client";
import {inject, Injectable, Service} from "@angular/core";
import {EntityConvert, PageDto} from "./contracts";
import {enumOptions, FilterableFieldDef, FilterFrom, Filterable} from "../../../utils/types/type-pivoter";

export interface ETripAllocSummaryDto {
    tripId: string;
    roomCount: number;
    memberCount: number;
}

export interface ETripDto {
    id: string;
    location: string;
    dateFrom: Date;
    dateTo: Date;
    allocs: ETripAllocSummaryDto;
}
export interface ERoomDto {
    id: string;
    name: string;
    memberIds: string[];
}

export const TripFilterFields = {
    Location: { type: Filterable.String,   name: 'filterByLocation' },
    DateFrom: { type: Filterable.Date,   name: 'filterByDateFrom' },
    DateTo: { type: Filterable.Date,   name: 'filterByDateTo' },

} satisfies Record<string, FilterableFieldDef>;
export enum TripSortCategory { DateFromAsc="dateFrom",  DateFromDesc="-dateFrom", DateToAsc="dateTo", DateToDesc="-dateTo", NotAllocatedAsc="allocs", NotAllocatedDesc="-allocs"}
export type TripFilter = FilterFrom<typeof TripFilterFields> ;

export enum RoomSortCategory {name="Name", memberCount="MemberCount"}
export const RoomFilterFields = {
    Name: {type: Filterable.String, name: 'filterByName'}
}satisfies Record<string, FilterableFieldDef>;
export type RoomFilter = FilterFrom<typeof RoomSortCategory>;
export abstract class TripRepo {
    abstract loadTrips(tourId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], location?: string, dateFrom?: Date, dateTo?: Date): Observable<PageDto<TripDto>>;
    abstract loadRooms(tripId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], roomId? : string, roomName? : string) : Observable<PageDto<RoomDto>>;
    RoomEntityConvert : EntityConvert<Room, ERoomDto> = (pl: ERoomDto) => ({id: pl.id, name: pl.name, memberIds: new Set(pl.memberIds) })
    TripEntityConvert : EntityConvert<Trip, ETripDto> = (pl: ETripDto) => ({id: pl.id, location: pl.location, dateFrom: pl.dateFrom, dateTo: pl.dateTo, allocs: pl.allocs})

}
@Injectable()
export class ApiTripRepo extends TripRepo {
    private readonly tourClient = inject(TourClient);
    loadTrips(tourId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[],  location?: string, dateFrom?: Date, dateTo?: Date ): Observable<PageDto<TripDto>> {
        return this.tourClient.trips(tourId, pageSize, pageNumber, sorts, undefined, location, dateFrom, dateTo, groupId);
    }
    loadRooms(tripId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], roomId? : string, roomName? : string) : Observable<PageDto<RoomDto>> {
        return this.tourClient.trip(tripId, pageSize,  pageNumber, sorts, roomId, roomName, groupId);
    }




}
