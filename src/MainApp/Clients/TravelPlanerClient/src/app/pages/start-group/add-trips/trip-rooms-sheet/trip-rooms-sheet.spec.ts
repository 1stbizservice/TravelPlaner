import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripRoomsSheet } from "./trip-rooms-sheet";

describe("TripRoomsSheet", () => {
  let component: TripRoomsSheet;
  let fixture: ComponentFixture<TripRoomsSheet>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripRoomsSheet],
    }).compileComponents();

    fixture = TestBed.createComponent(TripRoomsSheet);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
