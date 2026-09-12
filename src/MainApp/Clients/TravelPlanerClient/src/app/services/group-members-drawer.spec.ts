import { TestBed } from "@angular/core/testing";

import { GroupMembersDrawer } from "./group-members-drawer";

describe("GroupMembersDrawer", () => {
  let service: GroupMembersDrawer;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(GroupMembersDrawer);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
