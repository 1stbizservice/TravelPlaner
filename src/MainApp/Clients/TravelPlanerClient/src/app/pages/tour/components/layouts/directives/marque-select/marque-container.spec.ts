import { MarqueSelect } from "./marque-select.directive";
import {inject, Renderer2} from "@angular/core";

describe("MarqueContainer", () => {
  it("should create an instance", () => {
    const directive = new MarqueSelect(inject(Renderer2));
    expect(directive).toBeTruthy();
  });
});
