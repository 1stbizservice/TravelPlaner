import { ComponentFixture, TestBed } from "@angular/core/testing";

import { StartGroup } from "./start-group.component";

describe("StartGroup", () => {
  let component: StartGroup;
  let fixture: ComponentFixture<StartGroup>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StartGroup],
    }).compileComponents();

    fixture = TestBed.createComponent(StartGroup);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
