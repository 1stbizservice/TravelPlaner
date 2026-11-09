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
import {addBulkTrip} from "../infras/fixtures/bulk-fixture";
import {FakeTourWorld} from "../infras/fixtures/fake-tour-world";
import {toObservable} from "@angular/core/rxjs-interop";
import {delay, filter} from "rxjs";
import {isEqual, result} from "lodash";
import {DefaultRoomsPageSize, PageSizes} from "../../../src/app/utils/constants/numbers";
import {DraftSlice, emptyDraft} from "../../../src/app/pages/tour/clapp/shared/draft-slice/draft-slice";
import {RoomAllocation, Trip} from "../../../src/app/pages/tour/cldomain/tour.model";
import {provideRouter} from "@angular/router";
import {TOUR_ROUTES} from "../../../src/app/pages/tour/routes/tour.routes";
import {TourEditor} from "../../../src/app/pages/tour/components/editor/tour-editor/tour-editor";
import {RouterTestingHarness} from "@angular/router/testing";
import {TourBrowse} from "../../../src/app/pages/tour/components/browse/tour-browse/tour-browse";
import {DefaultTranspiler, provideTransloco, TRANSLOCO_TRANSPILER} from "@jsverse/transloco";
import {APP_LANG_DEFS, DEFAULT_LANG} from "../../../src/app/utils/constants/i18n";
import {isDevMode} from "@angular/core";
import {TranslocoHttpLoader} from "../../../src/app/transloco-loader";
import {translocoProvider} from "../../../src/app/app.config";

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
    it('add saved trip to draft deleted after store delete', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.deleteTrip(IDS.TRIP_A);
        expect.assert.isTrue( tourEditorStore.TripsDraft().deleted.includes(IDS.TRIP_A));
    })
    it('can load rooms from storage and delete room after a room deleted and store destroyed', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        app.tick();
        app.restart();
        tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);

        app.tick();
        expect.assert.isTrue(tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.includes(IDS.ROOM_A1_FULL))
        expect(tourEditorStore.MergedRooms()[IDS.TRIP_A][IDS.ROOM_A1_FULL]).toBe(undefined);
        tourEditorStore.removeRoom(IDS.ROOM_A2_PARTIAL);

        expect.assert.isTrue(tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.includes(IDS.ROOM_A2_PARTIAL))

    })
    it('marque select rooms of a trip correctly', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        tourEditorStore.toggleRow(IDS.ROOM_A1_FULL);
        tourEditorStore.toggleRow(IDS.ROOM_A2_PARTIAL);
        let validSelectedIds = tourEditorStore.effectiveSelected;
        expect(validSelectedIds()).toContain(IDS.ROOM_A1_FULL)
        expect(validSelectedIds()).toContain(IDS.ROOM_A2_PARTIAL)
        tourEditorStore.toggleRow(IDS.ROOM_A2_PARTIAL);
        expect(validSelectedIds()).not.toContain(IDS.ROOM_A2_PARTIAL)

        tourEditorStore.selectTrip(IDS.TRIP_B)
        expect(validSelectedIds().size).toEqual(0);

        tourEditorStore.selectTrip(IDS.TRIP_A)
        expect(validSelectedIds()).toContain(IDS.ROOM_A1_FULL)

        tourEditorStore.selectTrip(IDS.TRIP_B)
        tourEditorStore.togglePage();
        tourEditorStore.removeSelectedRooms();
        let deletedRooms = tourEditorStore.RoomsDraft()[IDS.TRIP_B].deleted;
        expect(deletedRooms).not.toContain(IDS.ROOM_A1_FULL)

        tourEditorStore.selectTrip(IDS.TRIP_A)
        tourEditorStore.toggleRow(IDS.ROOM_A1_FULL)
        expect(validSelectedIds()).toContain(IDS.ROOM_A1_FULL)

        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        tourEditorStore.toggleRow(IDS.ROOM_A2_PARTIAL)

        expect(validSelectedIds()).not.toContain(IDS.ROOM_A1_FULL)

    })

    it('remove member from a room and restore editor store, still can read the room members', ()=> {

        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();

        tourEditorStore.removeRoomMember(IDS.ROOM_A1_FULL, [IDS.M1]);
        app.tick();
        app.restart();
        tourEditorStore =  app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();

        expect(tourEditorStore.RoomsDraft()[IDS.TRIP_A].updated[IDS.ROOM_A1_FULL].memberIds).not.toContain(IDS.M1)

    })
    it('select room in trip A, switch to trip B and delete all selected.' +
        ' trip B should not add any room into draft deleted', () => {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        tourEditorStore.toggleRow(IDS.ROOM_A1_FULL);
        tourEditorStore.selectTrip(IDS.TRIP_B);
        app.tick();
        tourEditorStore.removeSelectedRooms();
        expect(tourEditorStore.RoomsDraft()[IDS.TRIP_B].deleted.length).toEqual(0);

    })
    it('add duplicated member into rooms get ignore', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        expect(tourEditorStore.MergedRooms()[IDS.TRIP_A][IDS.ROOM_A1_FULL].memberIds.filter(id => id === IDS.M1).length).toEqual(1)
        tourEditorStore.addRoomMembers(IDS.ROOM_A1_FULL, [IDS.M1])
        expect(tourEditorStore.MergedRooms()[IDS.TRIP_A][IDS.ROOM_A1_FULL].memberIds.filter(id => id === IDS.M1).length).toEqual(1)

    })
    it('remove same room twice from a trip, only get 1 in draft deleted', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        expect(tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.filter(r=> r===IDS.ROOM_A1_FULL).length).toEqual(1);

    })
    it('restore with no edits, merged trips can be read', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        app.restart();
        tourEditorStore =  app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        expect( tourEditorStore.MergedTrips().length).toEqual(3)
        const tour1Trips = [IDS.TRIP_A, IDS.TRIP_B, IDS.TRIP_C];
        expect( tourEditorStore.MergedTrips().filter(t=> tour1Trips.includes(t.id)).length).toEqual(3);

    })
    it('delete saved room, rooms draft change', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        expect( tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.filter(r=> r === IDS.ROOM_A1_FULL).length).toEqual(0)
        tourEditorStore.removeRoom(IDS.ROOM_A1_FULL);
        expect( tourEditorStore.RoomsDraft()[IDS.TRIP_A].deleted.filter(r=> r === IDS.ROOM_A1_FULL).length).toEqual(1)
        expect(tourEditorStore.MergedRooms()[IDS.TRIP_A][IDS.ROOM_A1_FULL]).toBe(undefined)

    })
    it(' mark as IsModified when trip or rooms edited', ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        expect(tourEditorStore.IsModified()).toBe(false);

        tourEditorStore.removeRoomMember(IDS.ROOM_A1_FULL, [IDS.M1]);
        expect(tourEditorStore.IsModified()).toBe(true);

    })
    
    it('loads a trip with 150 rooms, all rooms should be loaded correctly',async () => {
        const totalRooms = DefaultRoomsPageSize + PageSizes[0]       ;
        const totalMembers = Math.ceil((totalRooms/2));
        let world = app.get(FakeTourWorld);
        const bulkTripResult = addBulkTrip(world, {groupId: IDS.G1, tripId: IDS.TRIP_A, totalRooms, totalMembers });
        vi.useFakeTimers();
        const repo = app.get(TripRepo) as FakeTripRepo;
        const load = repo.loadRooms.bind(repo);

        repo.loadRooms = (...result)=> load(...result).pipe(delay(50));

        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();

        await vi.advanceTimersByTimeAsync(50);
        app.tick();
        expect(tourEditorStore.RoomsBaseLoadStatus()[IDS.TRIP_A]).toBe('loading')
        expect(Object.values(tourEditorStore.RoomsBase()[IDS.TRIP_A]).length).toBe(DefaultRoomsPageSize)

        await vi.advanceTimersByTimeAsync(50);
        app.tick();
        expect(tourEditorStore.RoomsBaseLoadStatus()[IDS.TRIP_A]).toBe('idle')
        expect(Object.values(tourEditorStore.RoomsBase()[IDS.TRIP_A]).length).toBe(totalRooms)

        const rooms =Object.values(tourEditorStore.RoomsBase()[IDS.TRIP_A]);
        expect(world.roomsOfTrip(IDS.TRIP_A).map(r=> r.id)).toEqual(expect.arrayContaining(rooms.map(r=> r.id)))

    })

    it('moves between 2 trip A<->B, api delete a trip during A->B switch, B->A should receive updated rooms ', async ()=> {
       vi.useFakeTimers();
        let world = app.get(FakeTourWorld);
       const repo = app.get(TripRepo) as FakeTripRepo;
       const load = repo.loadRooms.bind(repo);
       repo.loadRooms = (...result)=> load(...result).pipe(delay(50));
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        await vi.advanceTimersByTimeAsync(50);
        expect(Object.values(tourEditorStore.RoomsBase()[IDS.TRIP_A]).length).toBe(4)
        world.data.rooms = world.data.rooms.filter(r=> r.id !==IDS.ROOM_A1_FULL);
        tourEditorStore.selectTrip(IDS.TRIP_B);
        app.tick();
        await vi.advanceTimersByTimeAsync(50);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        await vi.advanceTimersByTimeAsync(50);
        let rooms = tourEditorStore.ScopeRoomsBase();
        expect(rooms.some(r=> r.id === IDS.ROOM_A1_FULL)).toBe(false)

    })

    it('load trips of a tour, not edit trip. expect IsModified must be false, trip alloc count from api, moving room member make change trip alloc count and rooms draft', async ()=> {
        let tourEditorStore = app.get(TourEditorStore);
        let tourWord = app.get(FakeTourWorld);
        app.tick();
        expect(tourEditorStore.IsModified()).toBe(false);
        let trips = tourEditorStore.FilteredTrips()


        let tripsAgg = trips.reduce<Record<string, RoomAllocation>>(
            (acc, curr) => {acc[curr.id] = curr.allocs; return acc} , {})
        expect(tripsAgg).toEqual<Record<string, RoomAllocation>>({
            [IDS.TRIP_A] : {tripId: IDS.TRIP_A, roomCount: 4, memberCount: 6},
            [IDS.TRIP_B] : {tripId: IDS.TRIP_B, roomCount: 2, memberCount: 3},
            [IDS.TRIP_C] : {tripId: IDS.TRIP_C, roomCount: 0, memberCount: 0},
        })
        expect(tourEditorStore.TripsDraft()).toEqual(emptyDraft<Trip>());

        let newTrip =  tourEditorStore.newTrip();
        app.tick();
        expect(tourEditorStore.IsModified()).toBe(true);


        trips = tourEditorStore.FilteredTrips()

        tripsAgg = trips.reduce<Record<string, RoomAllocation>>(
            (acc, curr) => {acc[curr.id] = curr.allocs; return acc} , {})

        expect(tripsAgg).toEqual<Record<string, RoomAllocation>>({
            [newTrip.id] : {tripId: newTrip.id, roomCount: 0, memberCount: 0},
            [IDS.TRIP_A] : {tripId: IDS.TRIP_A, roomCount: 4, memberCount: 6},
            [IDS.TRIP_B] : {tripId: IDS.TRIP_B, roomCount: 2, memberCount: 3},
            [IDS.TRIP_C] : {tripId: IDS.TRIP_C, roomCount: 0, memberCount: 0},

        })
        tourEditorStore.selectTrip( IDS.TRIP_A);
        app.tick();

        tourEditorStore.removeRoomMember(IDS.ROOM_A1_FULL, [IDS.M1]);
        app.tick();
        tourEditorStore.setTripFilter(undefined, tourWord.data.trips.filter(t=> t.id === IDS.TRIP_A)[0].location)
        app.tick();
        trips = tourEditorStore.FilteredTrips()
        tripsAgg = trips.reduce<Record<string, RoomAllocation>>(
            (acc, curr) => {acc[curr.id] = curr.allocs; return acc} , {})
        expect(tripsAgg).toEqual<Record<string, RoomAllocation>>({
            [IDS.TRIP_A] : {tripId: IDS.TRIP_A, roomCount: 4, memberCount: 5},
        })

        let updatedRooms = Object.values(tourEditorStore.RoomsDraft()[IDS.TRIP_A].updated)
        expect(updatedRooms.length).toEqual(1)
        expect(updatedRooms[0].memberIds).toEqual(expect.arrayContaining([IDS.MINH_G1]));

        tourEditorStore.setTripFilter(undefined, '');
        tourEditorStore.selectTrip( IDS.TRIP_A);
        tourEditorStore.togglePage();
        tourEditorStore.removeSelectedRooms();
        app.tick();
        trips = tourEditorStore.FilteredTrips().filter(t=> t.id === IDS.TRIP_A);
        let rooms = tourEditorStore.MergedRooms();
        console.log(`merged rooms ${JSON.stringify(rooms)}`)
        expect(trips[0].allocs).toEqual<RoomAllocation>({tripId: IDS.TRIP_A, roomCount: 0, memberCount: 0})


    })

    it('tour A editor closed before save, open tour B editor and expect tour A draft not load from localStorage for tour B', async  () => {
        let tourEditorStore = app.get(TourEditorStore);
        tourEditorStore.selectTrip(IDS.TRIP_A);
        app.tick();
        tourEditorStore.updateTrip({location: 'location trip A changed', id: IDS.TRIP_A})
        app.tick();
        let tripsDraft = tourEditorStore.TripsDraft().updated[IDS.TRIP_A];
        expect(tripsDraft.location).toEqual('location trip A changed');

        app.restart();
        preselect(IDS.G1, IDS.T2)
        tourEditorStore = app.get(TourEditorStore);
        app.tick();
        expect(tourEditorStore.IsModified()).toBe(false);
        expect(Object.values(tourEditorStore.TripsDraft().updated).length).toBe(0);
        expect(Object.values(tourEditorStore.TripsDraft().added).length).toBe(0);
        expect(tourEditorStore.TripsDraft().deleted.length).toBe(0);

    })

    it('opens different Tour editor getting fresh draft store instead of previous Tour', async  ()=> {
        preselect(IDS.G1, IDS.T1);
        TestBed.configureTestingModule(
            {providers: [
                    provideRouter(TOUR_ROUTES),
                    {provide: GroupRepo, useClass: FakeGroupRepo},
                    {provide: TourRepo, useClass: FakeTourRepo},
                    {provide: TripRepo, useClass: FakeTripRepo},
                    translocoProvider
                ]
            }
        );
        TestBed.overrideComponent(TourEditor, {set: {template: ''}})
        TestBed.overrideComponent(TourBrowse, {set: {template: ''}})

        const routingHarness = await RouterTestingHarness.create();
        await  routingHarness.navigateByUrl('tours/trips');
        let storeEditorT1 = routingHarness.routeDebugElement!.injector.get(TourEditorStore);
        storeEditorT1.updateTrip({id: IDS.TRIP_A, location: 'new location'});

        await routingHarness.navigateByUrl('tours');
        const storeT1 = routingHarness.routeDebugElement!.injector.get(TourStore);
        storeT1.setSelectedEntityId(IDS.T2);

        await routingHarness.navigateByUrl('tours/trips');
        const storeEditorT2 = routingHarness.routeDebugElement!.injector.get(TourEditorStore);

        expect(isEqual(storeEditorT1, storeEditorT2)).toBe(false);
        expect(storeEditorT2.TripsDraft()).toEqual(emptyDraft<Trip>());

        await routingHarness.navigateByUrl('tours');
        storeT1.setSelectedEntityId(IDS.T1);

        await  routingHarness.navigateByUrl('tours/trips');
        storeEditorT1 = routingHarness.routeDebugElement!.injector.get(TourEditorStore);

        expect(storeEditorT1.TripsDraft().updated[IDS.TRIP_A].location).toEqual('new location')







    })
    


})


