import { ComponentFixture, TestBed } from "@angular/core/testing";

import { LimitedList } from "./limited-list";

describe("LimitedList", () => {
  let component: LimitedList;
  let fixture: ComponentFixture<LimitedList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LimitedList],
    }).compileComponents();

    fixture = TestBed.createComponent(LimitedList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
