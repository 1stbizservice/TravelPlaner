import { Component } from "@angular/core";
import {FormsModule, NG_VALIDATORS, NG_VALUE_ACCESSOR, ReactiveFormsModule} from "@angular/forms";
import {MatButton} from "@angular/material/button";
import {MatError, MatFormField, MatInput, MatLabel} from "@angular/material/input";
import {TranslocoDirective} from "@jsverse/transloco";
import {AuthComponent} from "../../../../services/interfaces/AuthComponent";
import {Observable} from "rxjs";

@Component({
  selector: "clapp-forgot-password",
    imports: [
        FormsModule,
        MatButton,
        MatError,
        MatFormField,
        MatInput,
        MatLabel,
        TranslocoDirective,
        ReactiveFormsModule
    ],
  templateUrl: "./forgot-password.html",
  styleUrl: "./forgot-password.scss",
    providers: [
        {
            useExisting: ForgotPassword,
            multi: true,
            provide: NG_VALUE_ACCESSOR
        },
        {
            useExisting: ForgotPassword,
            multi: true,
            provide: NG_VALIDATORS
        }
    ]
})
export class ForgotPassword extends  AuthComponent {
    protected override RenderError(err: any): string {
        return 'unimplement'
    }
    protected override RenderOnProcess(): string {
        return 'unimplement'
    }
    protected override GetServiceTask(): Observable<any> {
        return new Observable();
    }
    protected override MainFG = this.fb.group({
        email: this.emailControl
    })
    constructor() {
        super('ForgotPassword');
    }

}
