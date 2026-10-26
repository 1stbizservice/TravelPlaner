import { ComponentFixture, TestBed } from "@angular/core/testing";

import { TogglesGroup } from "../../../../../../../../src/app/pages/tour/components/layouts/toggles-group/toggles-group";

describe("TogglesGroup", () => {
  let component: TogglesGroup;
  let fixture: ComponentFixture<TogglesGroup>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TogglesGroup],
    }).compileComponents();

    fixture = TestBed.createComponent(TogglesGroup);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
