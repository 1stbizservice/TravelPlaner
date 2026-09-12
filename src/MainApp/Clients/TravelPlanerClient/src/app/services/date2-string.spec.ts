import { TestBed } from "@angular/core/testing";

import { Date2String } from "./date2-string";

describe("Date2String", () => {
  let service: Date2String;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Date2String);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
