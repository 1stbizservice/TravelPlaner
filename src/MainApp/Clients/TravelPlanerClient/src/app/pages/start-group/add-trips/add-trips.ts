import {
  Component,
  computed, effect,
  ElementRef,
  forwardRef, Inject,
  inject,
  Injectable,
  Signal,
  signal,
  ViewChild
} from "@angular/core";
import {TranslocoDirective} from "@jsverse/transloco";
import {  TripCard} from "./trip-card/trip-card";
import {MatButtonModule} from "@angular/material/button";
import {MatIconModule} from "@angular/material/icon";
import {TripForm} from "./trip-form/trip-form";
import {FormControl, FormGroup, NG_VALIDATORS, NG_VALUE_ACCESSOR, ReactiveFormsModule} from "@angular/forms";
import {SingleFormArrayComponent} from "../../../services/interfaces/SingleFormArrayComponent";
import moment, {Moment} from "moment";
import {toSignal} from "@angular/core/rxjs-interop";
import {MemberData, RoomBreakDown, TripData, TripsService} from "../../../services/trips/trips-service";
import { signalStore, withState, withMethods, withComputed, patchState } from '@ngrx/signals';


@Component({
  selector: "clapp-add-trips",
  imports: [
    TranslocoDirective, MatButtonModule, MatIconModule, TripCard, TripForm, ReactiveFormsModule
  ],
  templateUrl: "./add-trips.html",
  styleUrl: "./add-trips.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => AddTrips), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => AddTrips), multi: true},

  ]
})
export class AddTrips extends SingleFormArrayComponent<TripData, FormControl<TripData>>{
  private readonly _tripsService = inject(TripsService);
  protected override BuildElement(value: TripData): FormControl<TripData> {
    return  new FormControl<TripData>({
      id:value.id,
      location: value.location,
      dateFrom: value.dateFrom,
      dateTo: value.dateTo,
      roomsBreakDown: value.roomsBreakDown
    }, {nonNullable: true})
  }
  private readonly defaultEmptyTrip :TripData = {id: this._tripsService.NewId,
    location: '',
    dateFrom: moment(new Date()),
    dateTo:  moment(new Date()),
    roomsBreakDown: []}
  private readonly defaultEmptyTripControl = new FormControl<TripData>(this.defaultEmptyTrip, {nonNullable: true});

  protected readonly Trips = toSignal(this.MainFA.valueChanges, {initialValue: [this.defaultEmptyTrip]});

  public CurrentTripControl = signal(this.defaultEmptyTripControl);

  @ViewChild('track') track?: ElementRef<HTMLDivElement>;
  scrollTrack(dir: number): void {
    this.track?.nativeElement.scrollBy({ left: dir * 300, behavior: 'smooth' });
  }
  private selectedTrip = 0;

  constructor() {
    super("addTrips");
    this.LoadTrips();
    effect(() => {
      const serviceTrips = this._tripsService.Trips();

      this.Rebuild(serviceTrips);
      this.selectTrip(this.selectedTrip);
    });

  }

  private LoadTrips() {
    this._tripsService.Load().subscribe();

  }

  protected selectTrip($index: number)  {
    this.selectedTrip = $index;
    const control =  this.GetControl($index);
    if (!control) this.CurrentTripControl.set(this.defaultEmptyTripControl);
    else  this.CurrentTripControl.set(control);
  }
}

export type TripFormGroup = FormGroup<{
  id:  FormControl<number>,
  location:  FormControl<string>,
  dateTo:  FormControl<Moment | null>,
  dateFrom:  FormControl<Moment |null>,
  roomsBreakDown:  FormControl<RoomBreakDown[]>
}>

