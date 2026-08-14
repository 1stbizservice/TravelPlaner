import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripAddMember } from "./trip-add-member";

describe("TripAddMember", () => {
  let component: TripAddMember;
  let fixture: ComponentFixture<TripAddMember>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripAddMember],
    }).compileComponents();

    fixture = TestBed.createComponent(TripAddMember);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
