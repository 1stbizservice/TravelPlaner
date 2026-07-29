import {AbstractControl, ValidationErrors, ValidatorFn, Validators} from "@angular/forms";
import {StringPolicyResult} from "../api/generated-client";

export function StringValidator(policy: StringPolicyResult): ValidatorFn[] {
    const validators : ValidatorFn[] = [];
    if (policy.minLength > 0) validators.push(Validators.minLength(policy.minLength));
    if (policy.maxLength > 0) validators.push(Validators.maxLength(policy.maxLength));
    if (policy.requireDigit) validators.push(Validators.pattern(/\d/));
    if (policy.requireLowerCase) validators.push(Validators.pattern(/[a-z]/));
    if (policy.requireUpperCase) validators.push(Validators.pattern(/[A-Z]/));
    if (policy.requireNonAlphanumeric) validators.push(Validators.pattern(/[^a-zA-Z0-9]/));
    if (policy.uniqueChars > 1) validators.push((control: AbstractControl<string>): ValidationErrors|null => {
        if (!control.value) return null;
        let distinct = new Set(control.value).size;
        if (distinct < policy.uniqueChars) return  {UniqueChars: {Required: policy.uniqueChars, Attempted: distinct}};
        return null
    });
   return validators;
}