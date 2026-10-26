import { ComponentFixture, TestBed } from "@angular/core/testing";

import { ConfirmDialog } from "../../../../../../../../src/app/pages/tour/components/layouts/confirm-dialog/confirm-dialog";

describe("ConfirmDialog", () => {
  let component: ConfirmDialog;
  let fixture: ComponentFixture<ConfirmDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfirmDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(ConfirmDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
