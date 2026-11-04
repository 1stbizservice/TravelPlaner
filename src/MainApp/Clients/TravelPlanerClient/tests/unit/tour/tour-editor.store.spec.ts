import {preselect, setupTestBed, useCleanBrowserState} from "../infras/test-bed";
import {TourEditorStore} from "../../../src/app/pages/tour/clapp/tour.editor.store";
import {TourRepo} from "../../../src/app/pages/tour/cldomain/tour.repo";
import {FakeTourRepo} from "../infras/fake-tour.repo";
import {FakeGroupRepo} from  "../infras/fake-group.repo";
import {FakeTripRepo} from  "../infras/fake-trip.repo";

import {TourStore} from "../../../src/app/pages/tour/clapp/tour.store";
import {GroupRepo} from "../../../src/app/pages/tour/cldomain/group.repo";
import {TripRepo} from "../../../src/app/pages/tour/cldomain/trip.repo";
import {RosterStore} from "../../../src/app/pages/tour/clapp/members-roster.store";
import {IDS} from "../infras/fixtures/tour-fixture";
import {TestBed} from "@angular/core/testing";

describe('TourEditorStore', ()=> {
    useCleanBrowserState();
    let app : ReturnType<typeof setupTestBed>;

    beforeEach(()=> {
        preselect(IDS.G1, IDS.T1);
        app = setupTestBed([
            {provide: TourRepo, useClass: FakeTourRepo},
            {provide: GroupRepo, useClass: FakeGroupRepo},
            {provide: TripRepo, useClass: FakeTripRepo},
            TourEditorStore,
            TourStore,
            RosterStore
        ])
    })
    it('load tours correctly', () => {
        let tourStore = app.get(TourStore);
        let tourEditorStore = app.get(TourEditorStore);
        app.tick();
        let tripIds = Object.values(tourEditorStore.MergedTrips()).map(t=> t.id);
        let tripsOfTour1 = [IDS.TRIP_A, IDS.TRIP_B, IDS.TRIP_C];
        expect(tripIds).toEqual(expect.arrayContaining(tripsOfTour1))
        expect(tourStore.selectedEntityId()).equal(IDS.T1);
    })
    it('add saved room to draft deleted after store delete', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.deleteTrip(IDS.TRIP_A);
        expect.assert.isTrue( tourEditorStore.TripsDraft().deleted.has(IDS.TRIP_A));
    })
    it('can load rooms from storage and delete room after a room deleted and store destroyed', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        app.restart();
        tourEditorStore = app.get(TourEditorStore);
        app.tick();
        console.log('current tripId', tourEditorStore.selectedTripId());

        expect.assert.isTrue(tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.has(IDS.ROOM_A1_FULL))
        expect(tourEditorStore.MergedRooms()[IDS.TRIP_A][IDS.ROOM_A1_FULL]).toBe(undefined);
        tourEditorStore.removeRoom(IDS.ROOM_A2_PARTIAL);

        expect.assert.isTrue(tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.has(IDS.ROOM_A2_PARTIAL))

    })





})


