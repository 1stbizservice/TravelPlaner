import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TourBrowse } from "../../../../../../../../src/app/pages/tour/components/browse/tour-browse/tour-browse";

describe("TourBrowse", () => {
  let component: TourBrowse;
  let fixture: ComponentFixture<TourBrowse>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TourBrowse],
    }).compileComponents();

    fixture = TestBed.createComponent(TourBrowse);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
