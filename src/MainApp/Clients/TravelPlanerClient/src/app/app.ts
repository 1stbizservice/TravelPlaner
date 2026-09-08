import {afterNextRender, Component, computed, effect, inject, OnInit, signal} from '@angular/core';
import {EventType, Router, RouterLink, RouterLinkActive, RouterOutlet} from '@angular/router';
import {MatToolbar} from "@angular/material/toolbar";
import {MatButton, MatIconButton} from "@angular/material/button";
import {MatIcon} from "@angular/material/icon";
import {MatSidenav, MatSidenavContainer, MatSidenavContent} from "@angular/material/sidenav";
import {NavBar} from "./components/nav-bar/nav-bar";
import {ProgressService} from "./services/progress-service";
import {AuthService} from "./services/auth-service";
import {FreezePane} from "./components/freeze-pane/freeze-pane";
import {sign} from "node:crypto";
@Component({
  selector: 'clapp-root',
  imports: [RouterOutlet, FreezePane, NavBar],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private readonly _router = inject(Router);
  private readonly _progressService = inject(ProgressService);
  protected readonly FreezeMessage = this._progressService.FreezeMessage;
  public readonly ProgressState = this._progressService.State;

  constructor() {
    this._router.events.subscribe({
      next: (event) => {
        switch (event.type) {
          case EventType.RouteConfigLoadStart:
            this._progressService.start();
            break;
          case EventType.RouteConfigLoadEnd:
            this._progressService.stop(false);
            break;
        }
      }
    })

  }


}
