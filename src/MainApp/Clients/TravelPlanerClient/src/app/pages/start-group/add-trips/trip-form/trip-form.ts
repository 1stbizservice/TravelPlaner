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
import {RoomBreakDown, TripData} from "../trip-card/trip-card";
import {toSignal} from "@angular/core/rxjs-interop";
import {TripRoomForm} from "../trip-room-form/trip-room-form";
import {TripFormGroup} from "../add-trips";
import {MatAccordion} from "@angular/material/expansion";

@Component({
  selector: "app-trip-form",
  imports: [
    ToggleDirective,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatIconModule,
    MatButtonModule,
    MatInputModule,
    MatAutocompleteModule,
    MatDateRangeInput, MatDatepickerModule, MatTooltip, TripRoomForm, MatAccordion
  ],
  templateUrl: "./trip-form.html",
  styleUrl: "./trip-form.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripForm), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripForm), multi: true,}
  ]
})
export class TripForm //extends SingleFormGroupComponent
{
  private  readonly fb = inject(FormBuilder);
  protected readonly today = new Date();
  readonly mode = input<'empty'| 'existed'>('empty');
  public addTrip = output<TripData>()
  public cFormGroup =  input<TripFormGroup>(

          this.fb.group({
        id: new FormControl<number>(0, {nonNullable: true}),
        location: new FormControl<string>('', {nonNullable: true}),
        dateFrom: new FormControl<Moment|null>(moment(new Date())),
        dateTo: new FormControl<Moment|null>(moment(new Date()), {nonNullable: true}),
        roomsBreakDown: new FormControl<RoomBreakDown[]>([], {nonNullable: true}),
      })
  );
  protected  MainFG = this.cFormGroup();

  public CurrentRoomBreakdown = computed(()=>{
    const ct = this.cFormGroup();
    console.log("group changed");
    console.log(ct.controls.roomsBreakDown.getRawValue());
    return ct.controls.roomsBreakDown;
  })

  //     this.fb.group({
  //   id: new FormControl<number>(0, {nonNullable: true}),
  //   location: new FormControl<string>('', {nonNullable: true}),
  //   dateFrom: new FormControl<Date>(new Date(), {nonNullable: true}),
  //   dateTo: new FormControl<Date>(new Date(), {nonNullable: true}),
  //   roomsBreakDown: new FormControl<RoomBreakDown[]>([], {nonNullable: true}),
  // })

  public isFormValid = signal(false);

   constructor() {
    //super('tripForm');
    this.MainFG.valueChanges.subscribe((value)=>{
      console.log('tripForm')
      this.isFormValid.set(this.MainFG.valid);
    })
    effect(() => {
      this.MainFG = this.cFormGroup();
      //this.CurrentRoomBreakdown.set(this.MainFG.controls.roomsBreakDown);

      console.log('update form value')
    });


  }
  protected incrementRooms(number: number)  {

  }
  protected submit() {
    const rawValue = this.MainFG.getRawValue()
    console.log(rawValue)
    this.addTrip.emit({
      location: rawValue.location,
      dateTo: rawValue.dateTo,
      dateFrom: rawValue.dateFrom,
      id: rawValue.id,
      roomsBreakDown: rawValue.roomsBreakDown
    })

  }

  protected toggleLocationSuggestions() {

  }

  protected openMemberSelector() {

  }
}


