import {Component, input, output, OutputEmitterRef} from "@angular/core";

@Component({
  selector: "app-toggles-group",
  imports: [],
  templateUrl: "./toggles-group.html",
  styleUrl: "./toggles-group.scss",
})
export class TogglesGroup {
  public readonly label = input.required<string>();
  public readonly groups = input.required<ToggleData[]>();
  public readonly pressedKey = input.required<string>();


}
export class ToggleData  {
  key: string;
  name: string;
  icon: string;
  constructor(key: string,  name: string,  icon: string, onClick : (key: string)=> void ) {
    this.key = key;this.name = name; this.icon = icon; this.handler = onClick;
  }
  handler : (key: string) => void;

}


