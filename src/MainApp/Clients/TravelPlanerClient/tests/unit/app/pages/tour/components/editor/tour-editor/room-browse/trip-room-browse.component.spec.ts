import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripRoomBrowse } from "../../../../../../../../../src/app/pages/tour/components/editor/tour-editor/room-browse/trip-room-browse.component";

describe("RoomBrowse", () => {
  let component: TripRoomBrowse;
  let fixture: ComponentFixture<TripRoomBrowse>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripRoomBrowse],
    }).compileComponents();

    fixture = TestBed.createComponent(TripRoomBrowse);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
