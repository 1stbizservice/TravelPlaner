import {Component, computed, effect, inject, Signal, signal, WritableSignal} from "@angular/core";
import {AuthCard, AuthMode} from "../../components/auth-card/auth-card";
import {translateObjectSignal, translateSignal, TranslocoDirective, TranslocoService} from "@jsverse/transloco";
import {Login} from "../forms/login/login";
import {FormBuilder, FormControl, ReactiveFormsModule, Validators} from "@angular/forms";
import {RegisterOrganizer} from "../forms/register-organizer/register-organizer";
import {MatError, MatFormField, MatInput, MatLabel} from "@angular/material/input";
import {JsonPipe} from "@angular/common";
import {tap} from "rxjs";
import {MatButton} from "@angular/material/button";
import {ForgotPassword} from "../forms/forgot-password/forgot-password";

@Component({
  selector: "app-auth",
  imports: [
    AuthCard,
    ReactiveFormsModule,
    Login,
    RegisterOrganizer,
    MatFormField,
    MatLabel,
    MatInput,
    TranslocoDirective,
    JsonPipe,
    MatButton,
    MatError,
    ForgotPassword,
  ],
  templateUrl: "./auth.html",
  styleUrl: "./auth.scss",
})
export class Auth {
  private readonly _languageScope = {scope: 'auth'};
  private readonly _modes = ['login', 'register', 'forgot'];
  private readonly _modesData= this._modes.map(mode=> {
   return  {mode: mode, translation: translateObjectSignal(mode, {}, this._languageScope)}
  });
  private readonly _computedModesData = computed(()=> {
    return this._modesData.map(value => {
      const translation = value.translation() as AuthModeTranslation;
     return { mode: {value: value.mode, text: translation.name}, translation: translation} as AuthModeData
    })
  })

  private _currentModeIndex = signal(0);
  public currentMode = computed(()=> {
    return this._computedModesData()[this._currentModeIndex()];

  })
  public switchModes = computed(()=>{
    return this._computedModesData().filter(x=>['login', 'register'].includes(x.mode.value)).map(x=>x.mode)
  })

  constructor() {
    this.Fg.valueChanges .pipe(tap((value)=>{
      const isCurrentFormValid = this.Fg.get(this.currentMode().mode.value)?.valid;
      this.canSubmit.set(isCurrentFormValid ?? false);
    })
    ).subscribe()
  }


  public Fg = inject(FormBuilder).group({
    login: new FormControl({}),
    register:  new FormControl({}),
    forgetPw: new FormControl('', {validators: [Validators.required, Validators.email]})
  }, {updateOn: 'blur'})

  public canSubmit = signal(false);

  protected switchMode(event: any) {
    this._currentModeIndex.set(this._currentModeIndex() + 1 > 1 ? 0 : 1 );

  }

  protected onLogin() {

  }

  protected toForgotPassword() {
    this._currentModeIndex.set(2);
  }
}
export type AuthModeData = {
  mode: AuthMode,
  translation: AuthModeTranslation
}
type AuthModeTranslation = {
  name: string,
  title: string,
  subtitle: string,
  switchAction: string,
  switchPrompt: string,
  submit: string

}
