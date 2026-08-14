import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripMembersList } from "./trip-members-list";

describe("TripMembersList", () => {
  let component: TripMembersList;
  let fixture: ComponentFixture<TripMembersList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripMembersList],
    }).compileComponents();

    fixture = TestBed.createComponent(TripMembersList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
