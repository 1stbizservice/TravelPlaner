import {inject, Service, signal} from "@angular/core";
import {StringPolicyResult, UserClient} from "../api/generated-client";
import {catchError, of, tap} from "rxjs";
const DEFAULT_POLICY: StringPolicyResult = {  // ASP.NET Identity's own defaults
    minLength: 6, maxLength: 0, uniqueChars: 1,
    requireDigit: false, requireLowerCase: false,
    requireUpperCase: false, requireNonAlphanumeric: false,
};
@Service()
export class PasswordPolicyService {
    private readonly _httpClient = inject(UserClient);
    private readonly _policy = signal<StringPolicyResult>(DEFAULT_POLICY);
    public Policy = this._policy.asReadonly();
    load() {
        return this._httpClient.passwordPolicy().pipe(
            tap(x=>this._policy.set(x)),
            catchError(e=> {
                return of(null);
            })
        )
    }
}
