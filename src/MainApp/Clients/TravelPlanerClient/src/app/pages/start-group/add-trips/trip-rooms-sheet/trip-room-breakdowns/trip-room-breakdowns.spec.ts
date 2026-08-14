import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripRoomBreakdowns } from "./trip-room-breakdowns";

describe("TripRoomBreakdowns", () => {
  let component: TripRoomBreakdowns;
  let fixture: ComponentFixture<TripRoomBreakdowns>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripRoomBreakdowns],
    }).compileComponents();

    fixture = TestBed.createComponent(TripRoomBreakdowns);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
