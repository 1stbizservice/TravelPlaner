import { ComponentFixture, TestBed } from "@angular/core/testing";

import { ListingPage } from "../../../../../../../../src/app/pages/tour/components/layouts/listing-page/listing-page";

describe("ListingPage", () => {
  let component: ListingPage<any>;
  let fixture: ComponentFixture<ListingPage<any>>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ListingPage],
    }).compileComponents();

    fixture = TestBed.createComponent(ListingPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it("should create", () => {
    expect(component).toBeTruthy();
  });
});
