import {AbstractControl, ControlValueAccessor, FormGroup, ValidationErrors, Validator} from "@angular/forms";

export abstract class ASingleFGComponent<TValue extends { [K in keyof TValue]: AbstractControl<any, any, any>; }> implements ControlValueAccessor, Validator{

    protected abstract controlName: string;

    public abstract MainFG : FormGroup<TValue>;
    private _onChange = (value: TValue) => {};
    private _onTouched = () => {}
    registerOnChange(fn: any): void {
        this._onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this._onTouched = fn;
    }

    validate(control: AbstractControl<TValue>): ValidationErrors | null {
        return this.MainFG.valid ? null : {invalid: this.controlName}
    }
    writeValue(obj: any): void {
        this.MainFG.setValue(obj)
    }

}
