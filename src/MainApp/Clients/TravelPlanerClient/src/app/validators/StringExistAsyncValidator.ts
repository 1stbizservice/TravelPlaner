import {AbstractControl, AsyncValidatorFn} from "@angular/forms";
import {CheckExistServiceAsync} from "../services/interfaces/CheckExistService";
import {map} from "rxjs";

export function StringExistAsyncValidator(service: CheckExistServiceAsync) : AsyncValidatorFn {
    return (control: AbstractControl) => {
        return service.isExisted(control.value).pipe(map(x=> {
            return x ? {existed: true} : null;
        }))
    }
}
