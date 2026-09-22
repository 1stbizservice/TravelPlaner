import { TestBed } from "@angular/core/testing";

import { SidePanelDrawer } from "./side-panel-drawer";

describe("GroupMembersDrawer", () => {
  let service: SidePanelDrawer;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SidePanelDrawer);
  });

  it("should be created", () => {
    expect(service).toBeTruthy();
  });
});
