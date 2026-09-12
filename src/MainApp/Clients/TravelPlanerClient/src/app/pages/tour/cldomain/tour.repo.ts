import {Observable} from "rxjs";
import {Room, Tour, TourStatus, Trip} from "./tour.model";
import { RoomDto, TourClient, TourDto, TripDto} from "../../../api/generated-client";
import {inject, Injectable} from "@angular/core";
import {EntityConvert, PageDto} from "./contracts";
import {enumOptions, FilterableFieldDef, FilterFrom, Filterable} from "../../../utils/types/type-pivoter";


export interface ETourDto extends TourDto{}
export interface ETripDto extends TripDto{}
export interface ERoomDto extends RoomDto{}

export enum  TourSortCategory {name = 'name', statusAsc = 'status', statusDesc = '-status'}


export const TourFilterFields = {
    TourId:          { type: Filterable.String, name: 'filterByTourId' },
    Name: { type: Filterable.String,   name: 'filterByName' },
    Status:   { type: Filterable.Enum,   name: 'filterByTourStatus', options: enumOptions(TourStatus, {
        [TourStatus.OnGoing] : 'tourOnGoing',[TourStatus.Planning] : 'tourPlaning',[TourStatus.Archived] : 'tourArchived',
    }) },
    CreatedFrom: { type: Filterable.Date,   name: 'filterByDateFrom' },
    CreatedTo: { type: Filterable.Date,   name: 'filterByDateTo' },

} satisfies Record<string, FilterableFieldDef>;

export type TourFilter = FilterFrom<typeof TourFilterFields>

export enum TripSortCategory {location="location", dateFromAsc="dateFrom", dateToAsc="dateTo", dateFromDesc="-dateFrom", dateToDesc="-dateTo" }
export interface TripFilter {
    TripId?: string, Location? : string, DateFrom? : Date, DateTo? : Date
}
export enum RoomSortCategory {name="Name", memberCount="MemberCount"}
export interface RoomFilter {
    RoomId?: string, RoomName?: string
}
@Injectable()
export class TourRepo {
    private readonly tourClient = inject(TourClient);
    loadTours(groupId: string, pageSize: number, pageNumber: number, sorts: string[], tourId?: string, name?: string, status? : string, createdFrom? : Date, createdTo? : Date ): Observable<PageDto<TourDto>> {
        return this.tourClient.tourMany(groupId, pageSize, pageNumber, sorts,tourId, name, status, createdFrom, createdTo );
    }
    loadTrips(tourId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], tripId?: string, location?: string, dateFrom?: Date, dateTo?: Date ): Observable<PageDto<TripDto>> {
        return this.tourClient.tourSingle(tourId, groupId, pageSize, pageNumber, sorts, tripId, location, dateFrom, dateTo);
    }
    loadRooms(tripId: string, groupId: string, pageSize: number, pageNumber: number, sorts: string[], roomId? : string, roomName? : string) : Observable<PageDto<RoomDto>> {
        return this.tourClient.trip(tripId, pageSize,  pageNumber, sorts, roomId, roomName, groupId);
    }
    TourEntityConverter: EntityConvert<Tour, ETourDto> = (pl: ETourDto) => ({id: pl.id, name: pl.name, status: pl.status})
    RoomEntityConvert : EntityConvert<Room, ERoomDto> = (pl: ERoomDto) => ({id: pl.id, name: pl.name, memberIds: pl.memberIds })
    TripEntityConvert : EntityConvert<Trip, ETripDto> = (pl: ETripDto) => ({id: pl.id, location: pl.location, dateFrom: pl.dateFrom, dateTo: pl.dateTo, allocs: pl.allocs})

}
