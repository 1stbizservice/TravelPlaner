import { ComponentFixture, TestBed } from "@angular/core/testing";

import { RoomsPastePanel } from "../../../../../../../../../../src/app/pages/tour/components/editor/tour-editor/room-browse/rooms-paste-panel/rooms-paste-panel";

describe("RoomsPastePanel", () => {
  let component: RoomsPastePanel;
  let fixture: ComponentFixture<RoomsPastePanel>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RoomsPastePanel],
    }).compileComponents();

    fixture = TestBed.createComponent(RoomsPastePanel);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
