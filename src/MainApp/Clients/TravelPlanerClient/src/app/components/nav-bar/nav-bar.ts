import {Component, computed, inject, signal, Signal} from "@angular/core";
import {MatSidenavModule} from "@angular/material/sidenav";
import {RouterLink, RouterModule} from "@angular/router";
import {MatToolbarModule} from "@angular/material/toolbar";
import {MatIconModule} from "@angular/material/icon";
import {MatButton, MatIconButton} from "@angular/material/button";
import {NgTemplateOutlet} from "@angular/common";
import {BreakpointObserver} from "@angular/cdk/layout";
import {map} from "rxjs";
import {toSignal} from "@angular/core/rxjs-interop";
import {FormsModule} from "@angular/forms";
import {sign} from "node:crypto";
import {LangDefinition, TranslocoDirective, TranslocoPipe, TranslocoService} from "@jsverse/transloco";
import {MatMenu, MatMenuModule, MatMenuTrigger} from "@angular/material/menu";
import {LanguageService} from "../../services/language-service";
import {APP_LANGS, AppLang, isAppLang} from "../../utils/constants/i18n";
import {MatProgressBarModule} from "@angular/material/progress-bar";
import {ProgressService} from "../../services/progress-service";
import {AuthService} from "../../services/auth-service";
import {StandardProgressBar} from "../standard-progress-bar/standard-progress-bar";

@Component({
  selector: "app-nav-bar",
    imports: [MatSidenavModule, RouterModule, MatToolbarModule, MatIconModule, MatButton, MatIconButton, NgTemplateOutlet, FormsModule, MatMenuModule, TranslocoPipe, TranslocoDirective, MatProgressBarModule, StandardProgressBar],
  templateUrl: "./nav-bar.html",
  styleUrl: "./nav-bar.scss",
})
export class NavBar {
  private readonly bp = inject(BreakpointObserver);
  private readonly langService = inject(LanguageService);
  public readonly progressState = inject(ProgressService).State;

  public isCompact = toSignal(
      this.bp.observe('(max-width: 1024px)').pipe(map(s => s.matches)),
      { initialValue: false }
  );
  public supportedLangs: LangDefinition[] = this.langService.supportedLangs;
  public isActing = false;


  public isOpen = signal(false);

  public toggleSideNav() {
    if (this.isActing) return;
    this.isOpen.set(!this.isOpen());
  }

  protected setLang(id: string) {
    this.isActing = false;
    let appLand : AppLang = isAppLang(id) ? id : "en";
    this.langService.set(appLand);
    this.toggleSideNav();
  }
}
