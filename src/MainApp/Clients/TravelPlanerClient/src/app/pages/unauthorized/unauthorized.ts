import {Component, inject} from "@angular/core";
import {TranslocoDirective} from "@jsverse/transloco";
import {MatIcon} from "@angular/material/icon";
import {MatButton} from "@angular/material/button";
import {Router} from "@angular/router";

@Component({
  selector: "clapp-unauthorized",
  imports: [
    TranslocoDirective,
    MatIcon,
    MatButton
  ],
  templateUrl: "./unauthorized.html",
  styleUrl: "./unauthorized.scss",
})
export class Unauthorized {
  private readonly _router = inject(Router);
  protected goHome() {
    this._router.navigateByUrl("/").then();
  }
}
