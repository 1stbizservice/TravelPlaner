import { ComponentFixture, TestBed } from "@angular/core/testing";

import { MemberAssignDialog } from "../../../../../../../../src/app/pages/tour/components/form/member-assign-dialog/member-assign-dialog";
import {MAT_DIALOG_DATA, MatDialogRef} from "@angular/material/dialog";
import {RoomStore} from "../../../../../../../../src/app/pages/tour/components/form/member-assign-dialog/../../../clapp/room.store";
import {GroupClient, TourClient} from "../../../../../../../../src/app/pages/tour/components/form/member-assign-dialog/../../../../../api/generated-client";
import {TripStore} from "../../../../../../../../src/app/pages/tour/components/form/member-assign-dialog/../../../clapp/trip.store";
import {TourStore} from "../../../../../../../../src/app/pages/tour/components/form/member-assign-dialog/../../../clapp/tour.store";
import {DIALOG_DATA, DialogRef} from "@angular/cdk/dialog";

describe("MemberAssignDialog", () => {
  let component: MemberAssignDialog;
  let fixture: ComponentFixture<MemberAssignDialog>;

  let closedWith: unknown;
  const dialogRefStub = {
    close: (result?: unknown) => { closedWith = result; },
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MemberAssignDialog],
      providers: [

          GroupClient,
        TourClient,
        RoomStore,RoomStore, TripStore,TourStore,
        { provide: DialogRef, useValue: dialogRefStub },
        { provide: DIALOG_DATA, useValue: { id: 'testId', name: 'test' } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(MemberAssignDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
