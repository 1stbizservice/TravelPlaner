import {Component, ElementRef, forwardRef, inject, input, signal, ViewChild} from "@angular/core";
import {TranslocoDirective} from "@jsverse/transloco";
import {RoomBreakDown, TripCard, TripData} from "./trip-card/trip-card";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {TripForm} from "./trip-form/trip-form";
import {
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR,
  ReactiveFormsModule
} from "@angular/forms";
import {SingleFormArrayComponent} from "../../../services/interfaces/SingleFormArrayComponent";
import moment, {Moment} from "moment";

@Component({
  selector: "app-add-trips",
  imports: [
    TranslocoDirective, MatButtonModule, MatIconModule, TripCard, TripForm, ReactiveFormsModule
  ],
  templateUrl: "./add-trips.html",
  styleUrl: "./add-trips.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => AddTrips), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => AddTrips), multi: true,}
  ]
})
export class AddTrips extends SingleFormArrayComponent<TripData, TripFormGroup>{
  protected override BuildElement(value: TripData): FormGroup {
      return new FormGroup({
        id: new FormControl<number>(value.id),
        location: new FormControl<string>(value.location),
        dateTo: new FormControl<Moment|null>(value.dateTo?? null),
        dateFrom: new FormControl<Moment|null>(value.dateFrom?? null),
        roomsBreakDown: new FormControl<RoomBreakDown[]>(value.roomsBreakDown)
      })
  }
  protected readonly Trips = signal<TripData[]>( //resolve by service
      [
        {id: 101, location: "loc1", dateFrom: moment(new Date(2026, 7, 11)) ,  dateTo: moment(new Date(2026, 7, 13))
          , roomsBreakDown: [
            {name: "loc1room1", members: ["m11", "m12"]},
            {name: "loc1room2", members: ["m21"]},
          ]
        },
        {id: 102, location: "loc2", dateFrom: moment(new Date(2026, 7, 14)),  dateTo: moment(new Date(2026, 7, 17))
          , roomsBreakDown: [
            {name: "loc2room1", members: ["m11", "m12"]},
            {name: "loc2room2", members: ["m22", "m22"]},
          ]
        }
      ]
  )
  public CurrentTripControl = signal(this.GetControl(0));
  public OrganizeMembers = signal<string[]>(//resolve by service
      ["m11", "m12", "m22", "m21", "m23", "m24"]
  );
  @ViewChild('track') track?: ElementRef<HTMLDivElement>;
  scrollTrack(dir: number): void {
    this.track?.nativeElement.scrollBy({ left: dir * 300, behavior: 'smooth' });
  }
  constructor() {
    super("addTrips");
    this.Trips().forEach(e=> this.AddElement(e))
    this.CurrentTripControl.set(this.GetControl(0));
    this.MainFA.valueChanges.subscribe((value)=>{
      this.Trips.set(this.MainFA.getRawValue())
    })
  }



  protected selectTrip($index: number) {
    this.CurrentTripControl.set(this.MainFA.at($index));
  }

}

export type TripFormGroup = FormGroup<{
  id:  FormControl<number>,
  location:  FormControl<string>,
  dateTo:  FormControl<Moment | null>,
  dateFrom:  FormControl<Moment |null>,
  roomsBreakDown:  FormControl<RoomBreakDown[]>
}>
