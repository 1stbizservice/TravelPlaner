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


})


