import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripRoomForm } from "./trip-room-form";

describe("TripRoomForm", () => {
  let component: TripRoomForm;
  let fixture: ComponentFixture<TripRoomForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripRoomForm],
    }).compileComponents();

    fixture = TestBed.createComponent(TripRoomForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
