import {Component, computed, forwardRef, inject, signal} from "@angular/core";
import {
    MatList,
    MatListItem, MatListItemIcon,
    MatListItemTitle,
    MatListOption,
    MatSelectionList,
    MatSelectionListChange
} from "@angular/material/list";
import {SingleFormGroupComponent} from "../../../../../../services/interfaces/SingleFormGroupComponent";
import {
    FormBuilder,
    FormControl,
    FormGroup,
    NG_VALIDATORS,
    NG_VALUE_ACCESSOR,
    ReactiveFormsModule
} from "@angular/forms";
import {SingleFormArrayComponent} from "../../../../../../services/interfaces/SingleFormArrayComponent";
import {toSignal} from "@angular/core/rxjs-interop";
import {MemberData, TripsService} from "../../../../../../services/trips/trips-service";
import {MatIconButton} from "@angular/material/button";
import {MatIcon} from "@angular/material/icon";

@Component({
  selector: "clapp-trip-members-list",
    imports: [
        MatListOption,
        MatSelectionList,
        ReactiveFormsModule,
        MatList,
        MatListItem,
        MatListItemTitle,
        MatIconButton,
        MatIcon,
        MatListItemIcon
    ],
  templateUrl: "./trip-members-list.html",
  styleUrl: "./trip-members-list.scss",
    providers:[
        {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripMembersList), multi: true},
        {provide: NG_VALIDATORS, useExisting: forwardRef(() => TripMembersList), multi: true,}
    ]
})
export class TripMembersList extends SingleFormArrayComponent<MemberData, FormControl<MemberData>>{
    protected override BuildElement(value: MemberData): FormControl<MemberData> {
        return  new FormControl<MemberData>(value, {nonNullable: true});
    }
    private readonly _tripsService = inject(TripsService);



   constructor() {
       super("memberSelection");


   }

    protected select($event: MatSelectionListChange) {
        console.log($event);
    }
}
