import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TourEditor } from "../../../../../../../../src/app/pages/tour/components/editor/tour-editor/tour-editor";

describe("TourEditor", () => {
  let component: TourEditor;
  let fixture: ComponentFixture<TourEditor>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TourEditor],
    }).compileComponents();

    fixture = TestBed.createComponent(TourEditor);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
