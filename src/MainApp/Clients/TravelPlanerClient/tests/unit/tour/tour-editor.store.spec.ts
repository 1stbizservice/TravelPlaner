import {setupTestBed, useCleanBrowserState} from "../infras/test-bed";
import {TourEditorStore} from "../../../src/app/pages/tour/clapp/tour.editor.store";
import {TourRepo} from "../../../src/app/pages/tour/cldomain/tour.repo";
import {FakeTourRepo} from "../infras/fake-tour.repo";
import {TourStore} from "../../../src/app/pages/tour/clapp/tour.store";

describe('TourEditorStore', ()=> {
    useCleanBrowserState();
    let app : ReturnType<typeof setupTestBed>;
    beforeEach(()=> {
        app = setupTestBed([
            TourEditorStore,
            TourStore,
            {provide: TourRepo, useClass: FakeTourRepo},
            
        ])
    })
})


