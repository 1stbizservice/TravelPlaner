import {Moment} from "moment";
import {signalStore, type, withMethods, withState} from "@ngrx/signals";
import {entityConfig, withEntities} from "@ngrx/signals/entities";
import {inject} from "@angular/core";
import {TripsService} from "./trips-service";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {pipe} from "rxjs";

export interface Trip {
    id: string, dateFrom: Moment | Date, dateTo: Moment | Date, location: string
}
export interface Room {
    id: string, name: string, tripId: string
}
export  interface Member {
    id: string, name: string
}
const tripEntityConfig = entityConfig({
    entity: type<Trip>(), collection: 'trips'
})
const roomEntityConfig = entityConfig({
    entity: type<Room>(), collection: 'rooms'
})
const memberEntityConfig = entityConfig({
    entity: type<Member>(), collection: 'members'
})
export interface TourState {
    id: string, loading: boolean, allocs: Record<string, Record<string, string>>
}
const initTourState : TourState= {loading: true, id: '', allocs: {}}
export const TourStore = signalStore(
    withState<TourState>(initTourState),
    withEntities(tripEntityConfig),
    withEntities(roomEntityConfig),
    withEntities(memberEntityConfig),
    withMethods((state, service = inject(TripsService))=> ({
        loadTrips: rxMethod<string>(pipe(

        ))
    }))


)
