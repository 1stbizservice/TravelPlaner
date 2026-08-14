import {Component, computed, effect, forwardRef, inject, input, Input} from "@angular/core";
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
import {MatAccordion, MatExpansionModule} from "@angular/material/expansion";
import {MatBadge} from "@angular/material/badge";
import {MatListOption, MatSelectionList} from "@angular/material/list";
import {TripForm} from "../trip-form/trip-form";
import {SingleFormArrayComponent} from "../../../../services/interfaces/SingleFormArrayComponent";
import {toObservable, toSignal} from "@angular/core/rxjs-interop";
import {startWith, switchMap} from "rxjs";
import {TripRoomBreakdowns} from "./trip-room-breakdowns/trip-room-breakdowns";
import {RoomBreakDown} from "../../../../services/trips-service";

@Component({
    selector: "app-trip-rooms-sheet",
    imports: [MatButtonModule, MatIconModule, MatCheckboxModule, MatAccordion, MatExpansionModule, MatBadge, MatSelectionList, MatListOption, ReactiveFormsModule, TripRoomBreakdowns],
    templateUrl: "./trip-rooms-sheet.html",
    styleUrl: "./trip-rooms-sheet.scss",
    providers:[
        {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripRoomsSheet), multi: true},
        {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripRoomsSheet), multi: true,}
    ]
})
export class TripRoomsSheet extends SingleFormArrayComponent<RoomBreakDown, FormControl<RoomBreakDown>>{
    protected override BuildElement(value: RoomBreakDown): FormControl<RoomBreakDown> {
        return new FormControl<RoomBreakDown>(value, {nonNullable: true})
    }

    protected isInSheet =true;
    constructor() {
        super("tripRoomSheets");

    }

    protected done() {

    }



    protected addRoom() {
        this.AddElement({id: crypto.randomUUID(), name: '', members: []})
    }


    protected deleteRoom($event: string) {
        const index = this.MainFA.controls.findIndex(ctrl => ctrl.value.id == $event);
        this.RemoveElement(index);
    }
}


