import {Component, inject, input, Input, OnInit} from "@angular/core";
import {MatDialog, MatDialogModule} from "@angular/material/dialog";
import {MatProgressBar, MatProgressBarModule} from "@angular/material/progress-bar";
import {StandardProgressBar} from "../standard-progress-bar/standard-progress-bar";

@Component({
  selector: "app-freeze-pane",
  imports: [MatDialogModule, MatProgressBarModule, StandardProgressBar],
  templateUrl: "./freeze-pane.html",
  styleUrl: "./freeze-pane.scss",
})
export class FreezePane {
  constructor() {

  }
  public message = input("");
  public state = input<'running'| 'success'| 'error' | 'init'>('running');

}
