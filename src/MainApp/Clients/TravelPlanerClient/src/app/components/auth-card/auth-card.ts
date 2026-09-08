import {Component, input, InputSignal, output} from "@angular/core";
import {MatButton} from "@angular/material/button";
import {MatButtonToggle, MatButtonToggleGroup} from "@angular/material/button-toggle";
import {TranslocoDirective} from "@jsverse/transloco";

@Component({
  selector: "clapp-auth-card",
  imports: [
    MatButton,
    MatButtonToggleGroup,
    MatButtonToggle,
    TranslocoDirective
  ],
  templateUrl: "./auth-card.html",
  styleUrl: "./auth-card.scss",
})
export class AuthCard {
  public headerText: InputSignal<string>  = input.required();
  public subHeaderText: InputSignal<string> =  input.required();
  public switchText: InputSignal<string> =  input.required();
  public switchActionText: InputSignal<string> =  input.required();
  public submitDisabled: InputSignal<boolean> = input.required();
  public submitText: InputSignal<string> = input.required();
  public currentMode: InputSignal<AuthMode> = input.required();
  public listModes: InputSignal<AuthMode[]> = input.required();
  public switchMode = output<any>();
}

export type AuthMode = {
  value: string,
  text: string
}
