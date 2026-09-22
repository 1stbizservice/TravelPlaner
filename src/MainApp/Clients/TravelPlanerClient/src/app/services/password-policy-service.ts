import {computed, inject, Service, Signal, signal} from "@angular/core";
import {StringPoliciesDto, UserClient} from "../api/generated-client";
import {catchError, Observable, of, Subscription, tap} from "rxjs";
import {translate, translateSignal, TranslocoService} from "@jsverse/transloco";
const DEFAULT_POLICY: StringPoliciesDto = {  // ASP.NET Identity's own defaults
    minLength: 6, maxLength: 0, uniqueChars: 1,
    requireDigit: false, requireLowerCase: false,
    requireUpperCase: false, requireNonAlphanumeric: false,
    toJSON: ()=>{}, init: ()=>{}
};
@Service()
export class PasswordPolicyService {
    private state$ : Subscription | undefined;
    private readonly _httpClient = inject(UserClient);
    private readonly _policy = signal<StringPoliciesDto>(DEFAULT_POLICY);
    public Policy = this._policy.asReadonly();
    private readonly _hint = computed(()=>this.getPolicyHints( this._policy()))

    private readonly _hintKeys : Signal<string[]> = computed(()=>this._hint().hintKeys);
    private readonly _hintParams = computed(()=>this._hint().hintParams)

    //because translate change due to language switch at runtime;
    public TranslatedPolicy : Signal<string[]> = translateSignal(this._hintKeys, this._hintParams, {scope: 'start-group'}  );


    load() {
        if (!this.state$) {
            console.log("load policy");
            this.state$ = this._httpClient.passwordPolicy().pipe(
                tap(x=>this._policy.set(x)),
                catchError(e=> {
                    return of(null);
                })
            ).subscribe()
        }
        return this.state$;
    }

    private getPolicyHints(p : StringPoliciesDto)  {
        let hintKeys : string[]  = ['must-include']
        const hintParams: {[key: string]: string} = {};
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
