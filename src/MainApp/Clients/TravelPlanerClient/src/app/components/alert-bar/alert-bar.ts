import {Component, input} from "@angular/core";
import {MatIcon} from "@angular/material/icon";

@Component({
  selector: "clapp-alert-bar",
    imports: [
        MatIcon
    ],
  templateUrl: "./alert-bar.html",
  styleUrl: "./alert-bar.scss",
})
export class AlertBar {
  public message = input.required();
  public type = input<'error'| 'success' | 'warning'>();
}
