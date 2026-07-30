import {Component, computed, inject, OnInit, signal, Signal} from "@angular/core";
import {MatStepperModule} from "@angular/material/stepper";
import {MatIconModule} from "@angular/material/icon";
import {RouterModule} from "@angular/router";
import {
  AbstractControl,
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from "@angular/forms";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatInputModule} from "@angular/material/input";
import {MatButtonModule} from "@angular/material/button";
import {MatChipsModule} from "@angular/material/chips";
import {MatDatepickerModule} from "@angular/material/datepicker";
import {PasswordPolicyService} from "../../services/password-policy-service";
import {StringValidator} from "../../validators/StringValidator";
import {JsonPipe} from "@angular/common";
import {MatCheckboxModule} from "@angular/material/checkbox";
import {translateObjectSignal, translateSignal, Translation, TranslocoService} from "@jsverse/transloco";
import {RegisterOrganizer} from "./register-organizer/register-organizer";
import {AuthService} from "../../services/auth-service";
import {FreezePane} from "../../components/freeze-pane/freeze-pane";
import {ProgressService, ProgressState} from "../../services/progress-service";

@Component({
  selector: "app-start-group",
  imports: [MatStepperModule, MatIconModule, RouterModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatChipsModule, MatDatepickerModule, MatCheckboxModule, JsonPipe, RegisterOrganizer, FreezePane],
  templateUrl: "./start-group.component.html",
  styleUrl: "./start-group.component.scss",
})
export class StartGroup {
  private readonly transloco = inject(TranslocoService);
  private readonly _authService = inject(AuthService);
  public readonly _progressService = inject(ProgressService);

  public readonly AuthorState = this._authService.AuthorState;
  private readonly fb = inject(FormBuilder);
  public startGroupMainForm = this.fb.group({
    organizer: new FormControl(null, {validators: [Validators.required] })
  });

  protected registerUser() {
    this._progressService.setFreezeMessage('registering...');
    const data = this.startGroupMainForm.controls.organizer.value as unknown as RegisterPayload;
    this._authService.Register(data);
  }
}

type RegisterPayload = {
  email: string,
  displayName: string,
  password: string
}
