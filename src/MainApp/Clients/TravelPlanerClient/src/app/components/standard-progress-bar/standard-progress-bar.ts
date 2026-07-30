import {Component, effect, input} from "@angular/core";
import {MatProgressBar} from "@angular/material/progress-bar";

@Component({
  selector: "app-standard-progress-bar",
    imports: [
        MatProgressBar
    ],
  templateUrl: "./standard-progress-bar.html",
  styleUrl: "./standard-progress-bar.scss",
})
export class StandardProgressBar {
  constructor() {
    effect(() => {
      console.log('progress bar state ' + this.state());
    });
  }
  public  state = input<'running'| 'success'| 'error' | 'init'>('init');
}
