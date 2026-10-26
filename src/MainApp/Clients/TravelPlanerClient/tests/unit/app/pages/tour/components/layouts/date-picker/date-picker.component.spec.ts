import { ComponentFixture, TestBed } from "@angular/core/testing";

import { DatePicker } from "../../../../../../../../src/app/pages/tour/components/layouts/date-picker/date-picker";

describe("DatesPicker", () => {
  let component: DatePicker;
  let fixture: ComponentFixture<DatePicker>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DatePicker],
    }).compileComponents();

    fixture = TestBed.createComponent(DatePicker);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
