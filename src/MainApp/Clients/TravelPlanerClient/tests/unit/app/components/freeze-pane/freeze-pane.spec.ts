import { ComponentFixture, TestBed } from "@angular/core/testing";

import { FreezePane } from "../../../../../src/app/components/freeze-pane/freeze-pane";

describe("FreezePane", () => {
  let component: FreezePane;
  let fixture: ComponentFixture<FreezePane>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FreezePane],
    }).compileComponents();

    fixture = TestBed.createComponent(FreezePane);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
