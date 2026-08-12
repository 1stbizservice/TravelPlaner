import { ComponentFixture, TestBed } from "@angular/core/testing";

import { AddTrips } from "./add-trips";

describe("AddTrips", () => {
  let component: AddTrips;
  let fixture: ComponentFixture<AddTrips>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddTrips],
    }).compileComponents();

    fixture = TestBed.createComponent(AddTrips);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
