import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripMember } from "./trip-member";

describe("TripMember", () => {
  let component: TripMember;
  let fixture: ComponentFixture<TripMember>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripMember],
    }).compileComponents();

    fixture = TestBed.createComponent(TripMember);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
