import {Observable} from "rxjs";
import {Room, Tour, TourStatus, Trip} from "./tour.model";
import {ITourStatDto, RoomDto, TourClient, TourDto, TourStatDto, TripDto} from "../../../api/generated-client";
import {inject, Injectable, Service} from "@angular/core";
import {EntityConvert, PageDto} from "./contracts";
import {enumOptions, FilterableFieldDef, FilterFrom, Filterable} from "../../../utils/types/type-pivoter";


export interface ETourDto {
    id: string;
    imageUrl: string;
    name: string;
    status: TourStatus;
    createdAt: Date;
    trips: number;
    firstDateFrom?: Date;
    lastDateTo?: Date;
}
export interface TourStat extends TourStatDto {
}

export enum  TourSortCategory {Name = 'name', CreatedAtAsc = 'createdAt', CreatedAtDesc = '-createdAt'}

export const TourFilterFields = {
    Name: { type: Filterable.String,   name: 'filterByName' },
    Status:   { type: Filterable.Enum,   name: 'filterByStatus', options: enumOptions(TourStatus, {
        [TourStatus.OnGoing] : 'onGoing',[TourStatus.Planning] : 'planning',[TourStatus.Archived] : 'archived',
    }) },
    CreatedFrom: { type: Filterable.Date,   name: 'filterByDateFrom' },
    CreatedTo: { type: Filterable.Date,   name: 'filterByDateTo' },

} satisfies Record<string, FilterableFieldDef>;

export type TourFilter = FilterFrom<typeof TourFilterFields>

export abstract class TourRepo {
    abstract loadTours(groupId: string, pageSize: number, pageNumber: number, sorts: string[], tourId?: string, name?: string, status? : string, createdFrom? : Date, createdTo? : Date ): Observable<PageDto<TourDto>>;
    abstract LoadTourStat(groupId: string) : Observable<TourStatDto>;
    abstract TourEntityConverter:  EntityConvert<Tour, ETourDto>;

}

@Injectable()
export class ApiTourRepo implements  TourRepo{
    private readonly tourClient = inject(TourClient);
    loadTours(groupId: string, pageSize: number, pageNumber: number, sorts: string[], tourId?: string, name?: string, status? : string, createdFrom? : Date, createdTo? : Date ): Observable<PageDto<TourDto>> {
        return this.tourClient.tourMany(groupId, pageSize, pageNumber, sorts,tourId, name, status, createdFrom, createdTo );
    }

    LoadTourStat(groupId: string) {
        return this.tourClient.tourStat(groupId);
    }
    TourEntityConverter: EntityConvert<Tour, ETourDto> = (pl: ETourDto) => ({id: pl.id, name: pl.name, status: pl.status, createdAt: pl.createdAt, trips: pl.trips, firstDateFrom: pl.firstDateFrom, lastDateTo: pl.lastDateTo})

}
