import {AbstractControl, ControlValueAccessor, FormGroup, ValidationErrors, Validator} from "@angular/forms";
import {DestroyRef, Directive, inject, OnDestroy, OnInit, signal} from "@angular/core";
import {distinctUntilChanged, Subscription} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {json} from "node:stream/consumers";
@Directive()
export abstract class SingleFormGroupComponent implements ControlValueAccessor, Validator, OnInit {
    protected constructor(controlName: string) {

        this.controlName = controlName;
    }

    protected readonly destroyRef = inject(DestroyRef);
    protected abstract MainFG : FormGroup;
    protected readonly controlName: string;
    protected readonly noEmit = {emitEvent: false};
    private readonly _isValid = signal(false);
    protected readonly isFormValid = this._isValid.asReadonly();

    protected onValidatorChange = () => {};
    protected onChange = (value: any) => {};
    protected onTouched = () => {}

    ngOnInit(): void {
        this.MainFG.valueChanges
            .pipe(distinctUntilChanged(),takeUntilDestroyed(this.destroyRef))
            .subscribe((value)=> {
                this.onChange(this.MainFG.getRawValue());
                this._isValid.set(this.MainFG.valid);
            });
        this.MainFG.statusChanges
            .pipe(distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
            .subscribe(() => this.onValidatorChange());
    }
    registerOnChange(fn: any): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }
    writeValue(obj: any): void {
        obj ? this.MainFG.patchValue(obj, this.noEmit) : this.MainFG.reset({}, this.noEmit);
    }
    setDisabledState(isDisabled: boolean) {
        isDisabled ? this.MainFG.disable(this.noEmit) : this.MainFG.enable(this.noEmit);
    }
    validate(control:any): ValidationErrors | null {
        return this.MainFG.valid ? null : {invalid: this.controlName}
    }
    registerOnValidatorChange(fn: { (): void }) {
        this.onValidatorChange = fn;
    }

}
