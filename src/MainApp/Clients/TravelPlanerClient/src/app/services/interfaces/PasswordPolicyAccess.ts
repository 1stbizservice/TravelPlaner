import {computed, inject, Signal} from "@angular/core";
import {PasswordPolicyService} from "../password-policy-service";
import {UserService} from "../user-service";
import {translateSignal} from "@jsverse/transloco";
import {SingleFormGroupComponent} from "./SingleFormGroupComponent";

export abstract class PasswordPolicyAccess extends SingleFormGroupComponent {
    private readonly  _passwordPolicyService = inject(PasswordPolicyService);
    protected readonly passwordPolicy = this._passwordPolicyService.Policy;
    private readonly _policyTls : Signal<string[]>;

    public passwordHint = computed(() => {
        return this._policyTls().join(' ').replace(/, \s*$/, "");
    })
    protected constructor(controlName: string) {
        super(controlName);
        this._passwordPolicyService.load();
        const hints =  this.getPolicyHints();
        this._policyTls = translateSignal(hints.hintKeys, hints.hintParams, {scope: 'start-group'});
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
}
