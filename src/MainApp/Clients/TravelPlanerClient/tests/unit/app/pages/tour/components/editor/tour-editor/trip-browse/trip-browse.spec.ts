import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TripBrowse } from "../../../../../../../../../src/app/pages/tour/components/editor/tour-editor/trip-browse/trip-browse";

describe("TripBrowse", () => {
  let component: TripBrowse;
  let fixture: ComponentFixture<TripBrowse>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TripBrowse],
    }).compileComponents();

    fixture = TestBed.createComponent(TripBrowse);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
