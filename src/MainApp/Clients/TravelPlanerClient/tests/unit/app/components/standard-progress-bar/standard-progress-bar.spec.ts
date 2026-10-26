import { ComponentFixture, TestBed } from "@angular/core/testing";

import { StandardProgressBar } from "../../../../../src/app/components/standard-progress-bar/standard-progress-bar";

describe("StandardProgressBar", () => {
  let component: StandardProgressBar;
  let fixture: ComponentFixture<StandardProgressBar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StandardProgressBar],
    }).compileComponents();

    fixture = TestBed.createComponent(StandardProgressBar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
