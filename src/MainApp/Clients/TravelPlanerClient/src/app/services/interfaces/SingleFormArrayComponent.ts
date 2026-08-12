import {
    AbstractControl,
    ControlValueAccessor, FormArray,
    FormBuilder, FormControl,
    FormGroup, NonNullableFormBuilder,
    ValidationErrors,
    Validator
} from "@angular/forms";
import {DestroyRef, Directive, inject, OnDestroy, OnInit, signal} from "@angular/core";
import {Subscription} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {json} from "node:stream/consumers";
import {sign} from "node:crypto";
@Directive()
export abstract class SingleFormArrayComponent<TElement, TControl extends AbstractControl = FormControl> implements ControlValueAccessor, Validator, OnInit {
    protected constructor(controlName: string) {
        this.controlName = controlName;
    }

    protected readonly destroyRef = inject(DestroyRef);
    protected readonly MainFA = new FormArray<TControl>([]);
    protected readonly controlName: string;
    private readonly noEmit = {emitEvent: false};
    protected readonly noNull = { nonNullable: true }
    private readonly _isValid = signal(false);
    protected readonly isFormValid = this._isValid.asReadonly();
    private readonly _controlsCount = signal(0);
    protected readonly ControlCount = this._controlsCount.asReadonly();

    protected onValidatorChange = () => {};
    protected onChange = (value: TElement[]) => {};
    protected onTouched = () => {}

    protected abstract BuildElement(value: TElement) : TControl;

    private rebuild(elements: TElement[]): void {
        this.MainFA.clear(this.noEmit);
        elements.forEach(e=>{
            this.MainFA.push(this.BuildElement(e))
        });
        this.MainFA.updateValueAndValidity({onlySelf: true});
        this.onValidatorChange()
    }
    protected AddElement(value: TElement): void {
        this.MainFA.push(this.BuildElement(value));
        this.onTouched();
        this.onValidatorChange();
        this._controlsCount.set(this.MainFA.length);

    }
    protected RemoveElement(index: number) : void {
        this.MainFA.removeAt(index);
        this.onTouched();
        this.onValidatorChange();
        this._controlsCount.set(this.MainFA.length);

    }
    protected GetControl(index: number): TControl {

        return this.MainFA.at(index) as TControl;
    }

    ngOnInit(): void {
        this.MainFA.valueChanges
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe((value)=> {
                this.onChange(this.MainFA.getRawValue() as TElement[]);
                this._isValid.set(this.MainFA.valid);
            })
        this.MainFA.statusChanges
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(() => this.onValidatorChange());
    }
    registerOnChange(fn: any): void {
        this.onChange = fn;
    }
    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }
    writeValue(obj: TElement[]): void {
        this.MainFA.clear(this.noEmit);
        obj.forEach((r)=>{
            this.MainFA.push(this.BuildElement(r), this.noEmit)
        })
        this.onValidatorChange();
        console.log('form array changed at ', this.controlName);
        console.log(this.MainFA.getRawValue())
        this._controlsCount.set(this.MainFA.length);
    }
    setDisabledState(isDisabled: boolean) {
        isDisabled ? this.MainFA.disable(this.noEmit) : this.MainFA.enable(this.noEmit);
    }
    validate(control:any): ValidationErrors | null {
        return this.MainFA.valid ? null : {invalid: this.controlName}
    }
    registerOnValidatorChange(fn: { (): void }) {
        this.onValidatorChange = fn;
    }

}
