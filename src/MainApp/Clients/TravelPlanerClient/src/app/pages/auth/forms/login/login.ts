import {Component, DestroyRef, effect, inject, output, signal} from "@angular/core";
import {SingleFormGroupComponent} from "../../../../services/interfaces/SingleFormGroupComponent";
import {
  FormBuilder,
  FormControl,
  FormGroup,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR,
  ReactiveFormsModule,
  Validators
} from "@angular/forms";
import {PasswordPolicyAccess} from "../../../../services/interfaces/PasswordPolicyAccess";
import {UserService} from "../../../../services/user-service";
import {AuthService} from "../../../../services/auth-service";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatIconModule} from "@angular/material/icon";
import {MatInputModule} from "@angular/material/input";
import {MatButtonModule, MatIconButton} from "@angular/material/button";
import {MatCheckboxModule} from "@angular/material/checkbox";
import {NgOptimizedImage} from "@angular/common";
import {ActivatedRoute, Router, RouterLink} from "@angular/router";
import {StringValidator} from "../../../../validators/StringValidator";
import {TranslocoDirective, TranslocoService} from "@jsverse/transloco";
import {ToggleDirective} from "../../../../directives/toggle-directive";
import {finalize, Observable} from "rxjs";
import {RETURN_URL} from "../../../../utils/constants/strings";
import {safeReturnUrl} from "../../../../utils/helpers/validateString";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {ProgressService} from "../../../../services/progress-service";
import {AlertBar} from "../../../../components/alert-bar/alert-bar";
import {AuthComponent} from "../../../../services/interfaces/AuthComponent";

@Component({
  selector: "clapp-login",
  imports: [MatFormFieldModule, ReactiveFormsModule, MatIconModule, MatInputModule, MatButtonModule, MatCheckboxModule,  TranslocoDirective, ToggleDirective, AlertBar],
  templateUrl: "./login.html",
  styleUrl: "./login.scss",
  hostDirectives: [ToggleDirective],
  providers: [
    {
      useExisting: Login,
      multi: true,
      provide: NG_VALUE_ACCESSOR
    },
    {
      useExisting: Login,
      multi: true,
      provide: NG_VALIDATORS
    }
  ]
})
export class Login extends AuthComponent {
  protected override RenderError(err: any): string {
    return 'auth.invalidCredential'
  }
  protected override RenderOnProcess(): string {
    return 'auth.register.onProcess'
  }

  constructor() {
    super('Login');
  }

  public override MainFG = this.fb.group({
    email: this.emailControl,
    password: this.passwordControl,
    remember: new FormControl(false)
  })
  protected override GetServiceTask(): Observable<boolean> {
    return this._authService.Login({
      email: this.MainFG.controls.email.value ?? '',
      password: this.MainFG.controls.password.value ?? '',
      remember: this.MainFG.controls.remember.value ?? false,
    })
  }

}
