import {Component, effect, inject} from "@angular/core";
import {MatStepperModule} from "@angular/material/stepper";
import {MatIconModule} from "@angular/material/icon";
import {RouterModule} from "@angular/router";
import {
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  Validators
} from "@angular/forms";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatInputModule} from "@angular/material/input";
import {MatButtonModule} from "@angular/material/button";
import {MatChipsModule} from "@angular/material/chips";
import {MatDatepickerModule} from "@angular/material/datepicker";
import {MatCheckboxModule} from "@angular/material/checkbox";
import {RegisterOrganizer} from "../auth/forms/register-organizer/register-organizer";
import {AuthService} from "../../services/auth-service";
import {ProgressService} from "../../services/progress-service";
import {AddTrips} from "./add-trips/add-trips";

@Component({
  selector: "app-start-group",
  imports: [MatStepperModule, MatIconModule, RouterModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatChipsModule, MatDatepickerModule, MatCheckboxModule, RegisterOrganizer, AddTrips],
  templateUrl: "./start-group.component.html",
  styleUrl: "./start-group.component.scss",
})
export class StartGroup {
  private readonly _authService = inject(AuthService);
  public readonly _progressService = inject(ProgressService);

  public readonly AuthorState = this._authService.AuthorState;
  private readonly fb = inject(FormBuilder);
  public startGroupMainForm = this.fb.group({
    organizer: new FormControl(null, {validators: [Validators.required] })
  });

  constructor() {

  }


}

