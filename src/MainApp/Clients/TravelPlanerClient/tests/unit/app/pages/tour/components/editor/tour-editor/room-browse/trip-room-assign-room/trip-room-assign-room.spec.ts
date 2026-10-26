import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripRoomAssignRoom } from "../../../../../../../../../../src/app/pages/tour/components/editor/tour-editor/room-browse/trip-room-assign-room/trip-room-assign-room";

describe("TripRoomAssignRoom", () => {
  let component: TripRoomAssignRoom;
  let fixture: ComponentFixture<TripRoomAssignRoom>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripRoomAssignRoom],
    }).compileComponents();

    fixture = TestBed.createComponent(TripRoomAssignRoom);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
