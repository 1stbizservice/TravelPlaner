import { TestBed } from "@angular/core/testing";

import { DraftSlice } from "./draft-slice";

describe("DraftSlice", () => {
  let service: DraftSlice;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DraftSlice);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
