import { ComponentFixture, TestBed } from "@angular/core/testing";

import { LimitedList } from "../../../../../../../../src/app/pages/tour/components/layouts/limited-list/limited-list";

describe("LimitedList", () => {
  let component: LimitedList<{id: string}>;
  let fixture: ComponentFixture<LimitedList<{id: string}>>;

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
