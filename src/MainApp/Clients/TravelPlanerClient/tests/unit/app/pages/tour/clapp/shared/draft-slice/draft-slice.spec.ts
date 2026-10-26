import { TestBed } from "@angular/core/testing";

import {DraftSlice, DraftSliceService} from "../../../../../../../../src/app/pages/tour/clapp/shared/draft-slice/draft-slice";

describe("DraftSlice", () => {
  let service: DraftSliceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DraftSliceService);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
