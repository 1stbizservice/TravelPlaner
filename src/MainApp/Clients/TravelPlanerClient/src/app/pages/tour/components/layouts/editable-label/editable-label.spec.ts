import { ComponentFixture, TestBed } from "@angular/core/testing";

import { EditableLabel } from "./editable-label";
import {Room} from "../../../cldomain/tour.model";

describe("EditableLabel", () => {
  let component: EditableLabel<{id: string, name: string}>;
  let fixture: ComponentFixture<EditableLabel<{id: string, name: string}>>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditableLabel],
    }).compileComponents();

    fixture = TestBed.createComponent(EditableLabel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
