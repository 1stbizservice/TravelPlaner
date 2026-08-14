import {
    AbstractControl,
    ControlValueAccessor, FormArray,
    FormBuilder, FormControl,
    FormGroup, NonNullableFormBuilder,
    ValidationErrors,
    Validator
} from "@angular/forms";
import {DestroyRef, Directive, inject, OnDestroy, OnInit, signal} from "@angular/core";
import {distinctUntilChanged, Subscription} from "rxjs";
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
    private readonly _currentControls = signal<TControl[]>([]);
    protected readonly CurrentControls = this._currentControls.asReadonly();

    protected syncControls() {
        this._currentControls.set([...(this.MainFA.controls as TControl[])]);
    }

    protected onValidatorChange = () => {};
    protected onChange = (value: TElement[]) => {};
    protected onTouched = () => {}

    protected abstract BuildElement(value: TElement) : TControl;

    protected Rebuild(elements: TElement[]): void {
        this.MainFA.clear(this.noEmit);
        elements.forEach(e=>{
            this.MainFA.push(this.BuildElement(e))
        });
        this.MainFA.updateValueAndValidity({onlySelf: true});
        this.onValidatorChange()
        this.syncControls();
    }
    protected AddElement(value: TElement): void {
        this.MainFA.push(this.BuildElement(value));
        this.onTouched();
        this.onValidatorChange();
        this.syncControls();
    }
    protected RemoveElement(index: number) : void {
        this.MainFA.removeAt(index);
        this.onTouched();
        this.onValidatorChange();
        this.syncControls();

    }
    protected GetControl(index: number): TControl|null {
        return this.MainFA.at(index) as TControl ?? null;
    }

    ngOnInit(): void {
        this.MainFA.valueChanges
            .pipe(distinctUntilChanged(),takeUntilDestroyed(this.destroyRef))
            .subscribe((value)=> {
                this.onChange(this.MainFA.getRawValue() as TElement[]);
                this._isValid.set(this.MainFA.valid);
            })
        this.MainFA.statusChanges
            .pipe(distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
            .subscribe((value) => this.onValidatorChange());
    }
    registerOnChange(fn: any): void {

        this.onChange = fn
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
        this.syncControls();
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
