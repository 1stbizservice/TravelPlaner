import {Component, computed, inject, OnDestroy, Signal} from "@angular/core";
import {
    AbstractControl, ControlValueAccessor,
    FormBuilder,
    FormControl, FormGroup, NG_VALIDATORS, NG_VALUE_ACCESSOR,
    ReactiveFormsModule,
    ValidationErrors, Validator,
    Validators
} from "@angular/forms";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatInputModule} from "@angular/material/input";
import {StringValidator} from "../../../../validators/StringValidator";

import {MatCheckboxModule} from "@angular/material/checkbox";

import {JsonPipe} from "@angular/common";
import {StringExistAsyncValidator} from "../../../../validators/StringExistAsyncValidator";
import {UserService} from "../../../../services/user-service";

import {PasswordPolicyAccess} from "../../../../services/interfaces/PasswordPolicyAccess";
import {MatButton} from "@angular/material/button";
import {TranslocoDirective} from "@jsverse/transloco";
import {MatIcon} from "@angular/material/icon";
import {AlertBar} from "../../../../components/alert-bar/alert-bar";
import {AuthComponent} from "../../../../services/interfaces/AuthComponent";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {finalize, Observable} from "rxjs";
import {safeReturnUrl} from "../../../../utils/helpers/validateString";
import {RETURN_URL} from "../../../../utils/constants/strings";


@Component({
    selector: "clapp-register-organizer",
    imports: [
        ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatCheckboxModule, MatButton, TranslocoDirective, MatIcon, AlertBar
    ],
    templateUrl: "./register-organizer.html",
    styleUrl: "./register-organizer.scss",
    providers: [
        {
            useExisting: RegisterOrganizer,
            multi: true,
            provide: NG_VALUE_ACCESSOR
        },
        {
            useExisting: RegisterOrganizer,
            multi: true,
            provide: NG_VALIDATORS
        }
    ]
})
export class RegisterOrganizer extends AuthComponent {
    protected override RenderError(err: any): string {
        return 'auth.invalidCredential'
    }
    protected override RenderOnProcess(): string {
       return 'auth.register.onProcess'
    }
    private readonly userService = inject(UserService);

    protected override MainFG = this.fb.group({
        displayName: new FormControl(''),
        email: this.emailControl,
        password: this.passwordControl,
        rePassword: new FormControl('', {validators: [ Validators.required, this.ValidatePws ]}),
        agreeTerms: new FormControl(false, {validators: [Validators.requiredTrue]})
    })
    protected override GetServiceTask(): Observable<boolean>  {
        return this._authService.Register({
            displayName: this.MainFG.controls.email.value ?? '',
            email: this.MainFG.controls.email.value ?? '',
            password: this.MainFG.controls.password.value ?? ''
        })
    }
    constructor() {
        super("RegisterOrganizer");
        this.emailControl.addAsyncValidators(StringExistAsyncValidator(this.userService));
    }

    private ValidatePws(control: AbstractControl): ValidationErrors | null {
        if (control.parent instanceof FormGroup) {
            const group = control.parent;
            let pw = <string>group.get('password')?.value;
            let rpw = <string>group.get('rePassword')?.value;
            if (pw != rpw) return {passwordConfirmed: false}
        }
        return null;
    }
}
