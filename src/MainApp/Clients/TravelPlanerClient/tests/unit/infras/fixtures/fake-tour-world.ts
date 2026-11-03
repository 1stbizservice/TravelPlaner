import {Injectable} from "@angular/core";
import {seedWorld, SeedRoom, SeedTrip, TourWorld} from "./tour-fixture";

/**
 * One in-memory "database" shared by the three fake repos, so counts stay consistent
 * (tour.trips, trip.allocs, group.totalMembers are computed from the same rows).
 *
 * providedIn: 'root' → TestBed creates a fresh one for every test (TestBed resets after each test).
 * To customise data for one test, get it BEFORE injecting the stores (stores load in onInit):
 *
 *   const world = app.get(FakeTourWorld);
 *   world.data.rooms.push({...});
 *   const store = app.get(TourEditorStore);
 */
@Injectable({providedIn: 'root'})
export class FakeTourWorld {
    data: TourWorld = seedWorld();

    groupIdOfTour(tourId: string) {
        return this.data.tours.find(t => t.id === tourId)?.groupId;
    }
    groupIdOfTrip(tripId: string) {
        const trip = this.data.trips.find(t => t.id === tripId);
        return trip ? this.groupIdOfTour(trip.tourId) : undefined;
    }
    tripsOfTour(tourId: string): SeedTrip[] {
        return this.data.trips.filter(t => t.tourId === tourId);
    }
    roomsOfTrip(tripId: string): SeedRoom[] {
        return this.data.rooms.filter(r => r.tripId === tripId);
    }
}

/** Sort like the API: first sort term wins, "-key" = descending. Unknown keys keep seed order. */
export function sortByTerm<T>(rows: T[], sorts: string[], keys: Record<string, (row: T) => string | number | Date>): T[] {
    const term = sorts?.[0];
    if (!term) return rows;
    const desc = term.startsWith('-');
    const pick = keys[desc ? term.slice(1) : term];
    if (!pick) return rows;
    const val = (row: T) => { const v = pick(row); return v instanceof Date ? v.getTime() : v; };
    return [...rows].sort((a, b) => {
        const x = val(a), y = val(b);
        const cmp = typeof x === 'string' ? x.localeCompare(y as string) : (x as number) - (y as number);
        return desc ? -cmp : cmp;
    });
}
