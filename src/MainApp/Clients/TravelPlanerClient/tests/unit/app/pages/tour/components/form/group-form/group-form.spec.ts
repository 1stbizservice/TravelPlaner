import { ComponentFixture, TestBed } from "@angular/core/testing";

import { GroupForm } from "../../../../../../../../src/app/pages/tour/components/form/group-form/group-form";

describe("GroupForm", () => {
  let component: GroupForm;
  let fixture: ComponentFixture<GroupForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GroupForm],
    }).compileComponents();

    fixture = TestBed.createComponent(GroupForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
