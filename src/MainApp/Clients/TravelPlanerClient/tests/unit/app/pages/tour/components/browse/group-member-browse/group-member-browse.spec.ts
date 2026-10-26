import { ComponentFixture, TestBed } from "@angular/core/testing";

import { GroupMemberBrowse } from "../../../../../../../../src/app/pages/tour/components/browse/group-member-browse/group-member-browse";

describe("GroupMemberBrowse", () => {
  let component: GroupMemberBrowse;
  let fixture: ComponentFixture<GroupMemberBrowse>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GroupMemberBrowse],
    }).compileComponents();

    fixture = TestBed.createComponent(GroupMemberBrowse);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
