import { ComponentFixture, TestBed } from "@angular/core/testing";

import { GroupBrowse } from "../../../../../../../../src/app/pages/tour/components/browse/group-browse/group-browse";

describe("GroupBrowse", () => {
  let component: GroupBrowse;
  let fixture: ComponentFixture<GroupBrowse>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GroupBrowse],
    }).compileComponents();

    fixture = TestBed.createComponent(GroupBrowse);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
