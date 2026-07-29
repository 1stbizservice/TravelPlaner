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
  selector: 'app-root',
  imports: [RouterOutlet, MatToolbar, MatButton, MatIconButton, RouterLink, MatIcon, RouterLinkActive, MatSidenav, MatSidenavContainer, MatSidenavContent, NavBar, FreezePane],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private readonly _router = inject(Router);
  private readonly _progressService = inject(ProgressService);
  private readonly _authService =inject(AuthService);
  public showFreezePane = signal(false);
  public FreezePaneState: 'success' | 'running' = 'running';
  private readonly  AuthState = this._authService.AuthenState;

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
    afterNextRender({
      write: () => {
        this._authService.Authenticate(); // localStorage is safe here
      }
    });

    effect(() => {
      this.showFreezePane.set(true);
      console.log(this.AuthState());
      if (this.AuthState() == 'running') this.FreezePaneState = 'running';
      else {
        this.FreezePaneState = 'success';
        this.showFreezePane.set(false);
      }

    });


  }


}
