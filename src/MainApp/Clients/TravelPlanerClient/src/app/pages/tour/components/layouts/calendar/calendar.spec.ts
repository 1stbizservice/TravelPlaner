import { ComponentFixture, TestBed } from "@angular/core/testing";
import {DateCalendar} from "./calendar";


describe("Calendar", () => {
  let component: DateCalendar;
  let fixture: ComponentFixture<DateCalendar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DateCalendar],
    }).compileComponents();

    fixture = TestBed.createComponent(DateCalendar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
