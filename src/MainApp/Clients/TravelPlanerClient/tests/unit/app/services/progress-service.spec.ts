import { TestBed } from "@angular/core/testing";

import { ProgressService } from "../../../../src/app/services/progress-service";

describe("ProgressService", () => {
  let service: ProgressService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProgressService);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
