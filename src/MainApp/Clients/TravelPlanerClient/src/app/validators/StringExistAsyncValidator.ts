import {AbstractControl, AsyncValidatorFn, FormControl, ValidatorFn} from "@angular/forms";
import {CheckExistServiceAsync} from "../services/interfaces/CheckExistService";
import {map} from "rxjs";
import moment from "moment";

export function StringExistAsyncValidator(service: CheckExistServiceAsync) : AsyncValidatorFn {
    return (control: AbstractControl) => {
        return service.isExisted(control.value).pipe(map(x=> {
            return x ? {existed: true} : null;
        }))
    }
}

export function DateRangeValidator(dateFromCtrlName: string, dateToCtrlName: string) : ValidatorFn {
    return (control: AbstractControl) => {
        try {
            const dateFrom = control.get(dateFromCtrlName)?.getRawValue()  as Date;
            let dateTo: Date = control.get(dateToCtrlName)?.getRawValue()  as Date;
            const dF = moment(dateFrom);
            const dT = moment(dateTo);
            return dF.isSameOrBefore(dT) ? null : {
                range: "Date from not before date to"
            }
        } catch (e) {

        }
        return  {
            range: "Cast error"
        }
    }
}
