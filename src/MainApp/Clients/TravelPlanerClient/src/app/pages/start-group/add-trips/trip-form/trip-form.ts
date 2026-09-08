import {Component, computed, effect, forwardRef, inject, input, output, signal} from "@angular/core";
import {ToggleDirective} from "../../../../directives/toggle-directive";
import {
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR, NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators
} from "@angular/forms";
import {MatFormFieldModule} from "@angular/material/form-field";
import {MatIconModule} from "@angular/material/icon";
import {MatButtonModule} from "@angular/material/button";
import {MatInputModule} from "@angular/material/input";
import {MatAutocompleteModule} from "@angular/material/autocomplete";
import {MatDatepickerModule, MatDateRangeInput} from "@angular/material/datepicker";
import {MatTooltip} from "@angular/material/tooltip";
import {SingleFormGroupComponent} from "../../../../services/interfaces/SingleFormGroupComponent";
import moment, {Moment} from "moment";
import {toSignal} from "@angular/core/rxjs-interop";
import {TripRoomsSheet} from "../trip-rooms-sheet/trip-rooms-sheet";
import {TripFormGroup} from "../add-trips";
import {MatAccordion} from "@angular/material/expansion";
import {TripRoomBreakdowns} from "../trip-rooms-sheet/trip-room-breakdowns/trip-room-breakdowns";
import {randomUUID} from "node:crypto";
import {RoomBreakDown, TripData} from "../../../../services/trips/trips-service";

@Component({
  selector: "clapp-trip-form",
  imports: [
    ToggleDirective,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatIconModule,
    MatButtonModule,
    MatInputModule,
    MatAutocompleteModule,
    MatDateRangeInput, MatDatepickerModule, MatTooltip, TripRoomsSheet, MatAccordion, TripRoomBreakdowns
  ],
  templateUrl: "./trip-form.html",
  styleUrl: "./trip-form.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripForm), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripForm), multi: true,}
  ]
})
export class TripForm extends SingleFormGroupComponent
{
  private  readonly fb = inject(FormBuilder);
  protected readonly today = new Date();
  readonly mode = input<'empty'| 'existed'>('empty');
  public addTrip = output<TripData>()

  protected  MainFG = this.fb.group({
          id: new FormControl<string>(crypto.randomUUID(), {nonNullable: true}),
          location: new FormControl<string>(''),
          dateFrom: new FormControl<Moment|null>(moment(new Date())),
          dateTo: new FormControl<Moment|null>(moment(new Date())),
          roomsBreakDown: new FormControl<RoomBreakDown[]>([]),
  })


   constructor() {
    super('tripForm');


  }

  protected submit() {
    const rawValue = this.MainFG.getRawValue()
    this.addTrip.emit({
      location: rawValue.location ?? '',
      dateTo: rawValue.dateTo,
      dateFrom: rawValue.dateFrom,
      id: rawValue.id,
      roomsBreakDown: rawValue.roomsBreakDown ?? []
    })

  }

  protected toggleLocationSuggestions() {

  }

  protected openMemberSelector() {

  }
}


