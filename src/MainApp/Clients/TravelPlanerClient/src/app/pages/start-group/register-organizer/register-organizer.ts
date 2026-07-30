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
import {StringValidator} from "../../../validators/StringValidator";
import {PasswordPolicyService} from "../../../services/password-policy-service";
import {translateSignal} from "@jsverse/transloco";
import {MatCheckboxModule} from "@angular/material/checkbox";
import {Subscription} from "rxjs";
import {JsonPipe} from "@angular/common";
import {StringExistAsyncValidator} from "../../../validators/StringExistAsyncValidator";
import {UserService} from "../../../services/user-service";
import {AuthService} from "../../../services/auth-service";


@Component({
  selector: "app-register-organizer",
    imports: [
        ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatCheckboxModule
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
export class RegisterOrganizer implements ControlValueAccessor, Validator, OnDestroy {
    private readonly fb = inject(FormBuilder);
    private readonly passwordPolicy = inject(PasswordPolicyService).Policy;
    private readonly _policyTls : Signal<string[]>;
    private readonly userService = inject(UserService);
    public passwordHint = computed(() => {
        return this._policyTls().join(' ').replace(/, \s*$/, "");
    })

    public fg = this.fb.group({
        displayName: new FormControl(''),
        email: new FormControl('', {validators: [Validators.required, Validators.email], asyncValidators: [StringExistAsyncValidator(this.userService)],  updateOn: 'blur'}),
        password: new FormControl('', {validators: [...StringValidator(this.passwordPolicy()), Validators.required ]}),
        rePassword: new FormControl('', {validators: [ Validators.required, this.ValidatePws ]}),
        agreeTerms: new FormControl(false, {validators: [Validators.requiredTrue]})
    })

    constructor() {
        const hints =  this.getPolicyHints();
        this._policyTls = translateSignal(hints.hintKeys, hints.hintParams, {scope: 'start-group'});
        this.onChangeSub = this.fg.valueChanges.subscribe(value => this.onChange(value));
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
    private getPolicyHints()  {
        let hintKeys : string[]  = ['must-include']
        const hintParams: {[key: string]: string} = {};
        const p = this.passwordPolicy();
        const unique = p.uniqueChars;
        const minLength = p.minLength;
        if (p.requireLowerCase) hintKeys.push('lower-case');
        if (p.requireUpperCase) hintKeys.push('upper-case');
        if (p.requireNonAlphanumeric) hintKeys.push('special-characters');
        if (minLength > 0) {
            hintKeys.push('at-least-characters');
            hintParams['leastChars'] =  minLength.toString();
        }
        if (unique > 0 ) {
            hintKeys.push('at-least-unique-characters');
            hintParams['leastUniqueChars'] = unique.toString();
        }
        hintKeys = hintKeys.map(x=> 'passwordRules.' + x);
        return {hintKeys, hintParams}
    }

    validate(control: AbstractControl): ValidationErrors | null {
        return this.fg.valid ? null : {registerError: true};
    }
    registerOnValidatorChange?(fn: () => void): void {

    }

    writeValue(value: any): void {
        if (value) this.fg.setValue(value);
    }
    onTouched = () => {};
    onChange = (value: any) => {};
    onChangeSub: Subscription;
    registerOnChange(fn: any): void {
        this.onChange = fn;
    }
    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }
    setDisabledState?(isDisabled: boolean): void {
        if(isDisabled) this.fg.disable();
        else this.fg.enable();
    }
    ngOnDestroy(): void {
        this.onChangeSub.unsubscribe();
    }
}

