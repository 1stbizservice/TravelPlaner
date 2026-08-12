import {computed, effect, inject, OnInit, signal, Signal} from "@angular/core";
import {PasswordPolicyService} from "../password-policy-service";
import {UserService} from "../user-service";
import {translate, translateSignal} from "@jsverse/transloco";
import {SingleFormGroupComponent} from "./SingleFormGroupComponent";
import {StringPoliciesDto} from "../../api/generated-client";
import {stringAgg} from "../../utils/helpers/validateString";

export abstract class PasswordPolicyAccess extends SingleFormGroupComponent {
    private readonly  _passwordPolicyService = inject(PasswordPolicyService);
    private readonly  _policyTls = this._passwordPolicyService.TranslatedPolicy;
    protected readonly passwordPolicy = this._passwordPolicyService.Policy;

    public passwordHint = computed(() => {
        if (!this._policyTls()) return "";
        return stringAgg(this._policyTls());
    })
    protected constructor(controlName: string) {
        super(controlName);
        this._passwordPolicyService.load();

    }


}
