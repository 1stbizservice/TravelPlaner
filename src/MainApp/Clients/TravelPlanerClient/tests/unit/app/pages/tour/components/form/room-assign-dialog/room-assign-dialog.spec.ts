import { ComponentFixture, TestBed } from "@angular/core/testing";

import { RoomAssignDialog } from "../../../../../../../../src/app/pages/tour/components/form/room-assign-dialog/room-assign-dialog";

describe("RoomAssignDialog", () => {
  let component: RoomAssignDialog;
  let fixture: ComponentFixture<RoomAssignDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RoomAssignDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(RoomAssignDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
