import {Component, effect, inject, input, Input, OnInit} from "@angular/core";
import {MatDialog, MatDialogModule} from "@angular/material/dialog";
import {MatProgressBar, MatProgressBarModule} from "@angular/material/progress-bar";
import {StandardProgressBar} from "../standard-progress-bar/standard-progress-bar";
import {ProgressState} from "../../services/progress-service";

@Component({
  selector: "clapp-freeze-pane",
  imports: [MatDialogModule, MatProgressBarModule, StandardProgressBar],
  templateUrl: "./freeze-pane.html",
  styleUrl: "./freeze-pane.scss",
})
export class FreezePane {

  public message = input("");
  public state = input<ProgressState>('running');

}

