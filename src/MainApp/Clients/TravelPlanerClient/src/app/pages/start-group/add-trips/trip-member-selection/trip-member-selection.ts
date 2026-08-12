import {Component, computed, forwardRef, inject, signal} from "@angular/core";
import {MatListOption, MatSelectionList, MatSelectionListChange} from "@angular/material/list";
import {SingleFormGroupComponent} from "../../../../services/interfaces/SingleFormGroupComponent";
import {
    FormBuilder,
    FormControl,
    FormGroup,
    NG_VALIDATORS,
    NG_VALUE_ACCESSOR,
    ReactiveFormsModule
} from "@angular/forms";
import {SingleFormArrayComponent} from "../../../../services/interfaces/SingleFormArrayComponent";
import {toSignal} from "@angular/core/rxjs-interop";

@Component({
  selector: "app-trip-member-selection",
    imports: [
        MatListOption,
        MatSelectionList,
        ReactiveFormsModule
    ],
  templateUrl: "./trip-member-selection.html",
  styleUrl: "./trip-member-selection.scss",
    providers:[
        {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripMemberSelection), multi: true},
        {provide: NG_VALIDATORS, useExisting: forwardRef(() => TripMemberSelection), multi: true,}
    ]
})
export class TripMemberSelection extends SingleFormArrayComponent<string, FormControl<string>>{
    protected override BuildElement(value: string): FormControl<string> {
        return  new FormControl<string>(value, {nonNullable: true});
    }

    public Members = computed(()=>{
        const ct = this.ControlCount();
        return this.MainFA.getRawValue()
    })


   constructor() {
       super("memberSelection");


   }

    protected select($event: MatSelectionListChange) {
        console.log($event);
    }
}
