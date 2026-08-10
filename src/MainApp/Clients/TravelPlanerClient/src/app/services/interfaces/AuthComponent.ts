import {PasswordPolicyAccess} from "./PasswordPolicyAccess";
import {DestroyRef, inject, signal} from "@angular/core";
import {FormBuilder, FormControl, Validators} from "@angular/forms";
import {AuthService} from "../auth-service";
import {ActivatedRoute, Router} from "@angular/router";
import {ProgressService} from "../progress-service";
import {TranslocoService} from "@jsverse/transloco";
import {StringValidator} from "../../validators/StringValidator";
import {finalize, Observable} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {safeReturnUrl} from "../../utils/helpers/validateString";
import {RETURN_URL} from "../../utils/constants/strings";

export abstract class AuthComponent extends PasswordPolicyAccess {
    protected readonly fb = inject(FormBuilder);
    protected readonly _authService = inject(AuthService);
    protected _canSubmit = true;
    protected readonly _route = inject(ActivatedRoute);
    protected readonly _router = inject(Router);
    protected readonly _progressService = inject(ProgressService);
    protected readonly _transloco = inject(TranslocoService);
    protected readonly ErrorMessage = signal('');
    protected abstract RenderError(err: any) : string;
    protected abstract RenderOnProcess(): string;
    protected abstract GetServiceTask(): Observable<any>;

    protected constructor(name: string) {
        super(name);
    }
    protected emailControl = new FormControl('', {validators: [Validators.required, Validators.email], updateOn: 'blur'});
    protected passwordControl = new FormControl('', {validators: [...StringValidator(this.passwordPolicy()), Validators.required ]})
    protected submit() : void {
        if (!this._canSubmit) return;
        this._canSubmit = false;
        this._progressService.setFreezeMessage(this._transloco.translate(this.RenderOnProcess()));
        this._progressService.start();
        this.GetServiceTask().pipe(
            takeUntilDestroyed(this.destroyRef),
            finalize(() => {
                this._canSubmit = true;
            })
        ).subscribe({
            next: value => {
                this.ErrorMessage.set('');
                const url = safeReturnUrl(this._route.snapshot.queryParamMap.get(RETURN_URL)??'', '/')
                this._router.navigateByUrl(url).then(() => {
                    this._canSubmit =false;
                    this._progressService.stop();
                });
            },
            error: err => {
                this.ErrorMessage.set(this._transloco.translate(this.RenderError(err)));
                this._progressService.stop(true);
            }
        });
    }

}
