import {Component, effect, forwardRef, inject, input, Input} from "@angular/core";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {MatCheckboxModule} from "@angular/material/checkbox";
import {SingleFormGroupComponent} from "../../../../services/interfaces/SingleFormGroupComponent";
import {
    AbstractControl, ControlContainer,
    FormArray,
    FormBuilder, FormControl, FormControlDirective,
    FormGroup,
    NG_VALIDATORS,
    NG_VALUE_ACCESSOR,
    ReactiveFormsModule
} from "@angular/forms";
import {RoomBreakDown} from "../trip-card/trip-card";
import {MatAccordion, MatExpansionModule} from "@angular/material/expansion";
import {MatBadge} from "@angular/material/badge";
import {MatListOption, MatSelectionList} from "@angular/material/list";
import {TripForm} from "../trip-form/trip-form";
import {SingleFormArrayComponent} from "../../../../services/interfaces/SingleFormArrayComponent";
import {toObservable, toSignal} from "@angular/core/rxjs-interop";
import {startWith, switchMap} from "rxjs";
import {TripMember} from "../trip-member/trip-member";

@Component({
    selector: "app-trip-room-form",
    imports: [MatButtonModule, MatIconModule, MatCheckboxModule, MatAccordion, MatExpansionModule, MatBadge, MatSelectionList, MatListOption, ReactiveFormsModule, TripMember],
    templateUrl: "./trip-room-form.html",
    styleUrl: "./trip-room-form.scss",
    providers:[
        {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripRoomForm), multi: true},
        {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripRoomForm), multi: true,}
    ]
})
export class TripRoomForm extends SingleFormArrayComponent<RoomBreakDown, FormControl<RoomBreakDown>>{
    protected override BuildElement(value: RoomBreakDown): FormControl<RoomBreakDown> {
        return new FormControl<RoomBreakDown>(value, {nonNullable: true})
    }

    protected readonly fb = inject(FormBuilder);


    protected isInSheet =true;
    constructor() {
        super("tripRoomForm");


    }

    protected done() {

    }

    protected renameRoom($index: number, value: string) {
        
    }

    protected selectAllIntoRoom($index: number) {
        
    }

    protected select($index: number) {
        
    }

    protected openPopover($index: number) {
        
    }

    protected addRoom() {

    }
}


