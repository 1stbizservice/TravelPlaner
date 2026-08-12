import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripMemberSelection } from "./trip-member-selection";

describe("TripMemberSelection", () => {
  let component: TripMemberSelection;
  let fixture: ComponentFixture<TripMemberSelection>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripMemberSelection],
    }).compileComponents();

    fixture = TestBed.createComponent(TripMemberSelection);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
