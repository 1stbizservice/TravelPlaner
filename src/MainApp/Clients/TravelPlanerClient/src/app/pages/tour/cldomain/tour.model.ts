import {GroupMember} from "./group.model";

export interface Tour {
    id: string, name: string, status: TourStatus, createdAt: Date, trips: number
    ,  firstDateFrom: Date | undefined,
    lastDateTo: Date | undefined
}
export interface Trip {
    id: string, location: string, dateFrom: Date, dateTo: Date
}
export interface TripWithAllocs extends  Trip {
    allocs: RoomAllocation
}

export interface Room {
    id: string, name: string, memberIds: Array<string>
}
export interface RoomMember extends GroupMember {
    roomName: string
}

export type MemberRoomInfo = {
    id: string, name: string, roomId: string , roomName: string
}

export interface RoomAllocation {
    tripId: string, roomCount: number, memberCount: number
}
export interface Participant {
    id: string
}
export enum TourStatus {
    Planning = "Planning",
    OnGoing = "OnGoing",
    Archived = "Archived",
}

export interface LocationSuggestion {
    id: string, name: string, mapUrl: string, distance: number
}
