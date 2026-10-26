import { TestBed } from "@angular/core/testing";
import {LocalDateService} from "../../../../src/app/services/date2-string";


describe("Date2String", () => {
  let service: LocalDateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LocalDateService);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
