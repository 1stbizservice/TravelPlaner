import {Component, effect, input} from "@angular/core";
import {MatProgressBar} from "@angular/material/progress-bar";

@Component({
  selector: "clapp-standard-progress-bar",
    imports: [
        MatProgressBar
    ],
  templateUrl: "./standard-progress-bar.html",
  styleUrl: "./standard-progress-bar.scss",
})
export class StandardProgressBar {
  constructor() {
  }
  public  state = input<'running'| 'success'| 'error' | 'init'>('init');
}
