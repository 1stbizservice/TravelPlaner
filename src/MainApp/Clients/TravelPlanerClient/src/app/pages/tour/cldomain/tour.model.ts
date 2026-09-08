
export interface Tour {
    id: string, name: string, status: TourStatus
}
export interface Trip {
    id: string, location: string, dateFrom: Date, dateTo: Date, allocs: RoomAllocation
}
export interface Room {
    id: string, name: string, memberIds: string[]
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
