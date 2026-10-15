import {Component, computed, effect, inject, input} from "@angular/core";
import {FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators} from "@angular/forms";
import {DialogRef} from "@angular/cdk/dialog";
import {LocationSuggestion, Trip} from "../../../cldomain/tour.model";
import {TranslocoDirective} from "@jsverse/transloco";
import {TripStore} from "../../../clapp/trip.store";
import {DatePipe} from "@angular/common";
import moment, {months, weekdays} from "moment";
import {CalendarService, DateRange} from "../../../cldomain/contracts";
import {distinctUntilChanged, filter, map, merge, switchMap, tap, throwError} from "rxjs";
import {isEqual, sum} from "lodash";
import {toSignal} from "@angular/core/rxjs-interop";
import {LocalDatePipe} from "../../../../../services/date2-string";
import {EntityId} from "@ngrx/signals/entities";
import {throws} from "node:assert";

@Component({
  selector: "app-trip-form",
  imports: [
    FormsModule,
    ReactiveFormsModule,
    TranslocoDirective,
    DatePipe
  ],
  providers: [LocalDatePipe],

  templateUrl: "./trip-form.html",
  styleUrl: "./trip-form.scss",
})
export class TripForm {
  private readonly dialog = inject(DialogRef);
  private readonly tripStore = inject(TripStore);
  public readonly mode = input.required<'edit' | 'new'>();
  readonly suggestions = input<LocationSuggestion[]>([]);
  private readonly localDate = inject(LocalDatePipe);

  private readonly today = new Date();


  protected readonly formGroup = new FormGroup({
    location: new FormControl('', {validators: [Validators.required]}),
    dateFrom: new FormControl<Date>(this.today, {validators: [Validators.required]}),
    dateTo: new FormControl<Date>(this.today, {validators: [Validators.required]})
  })

  protected readonly pickedDateSummary = toSignal(
      merge(this.formGroup.controls.dateFrom.valueChanges, this.formGroup.controls.dateTo.valueChanges).pipe(
          map((value, index) => {
            const dateFromStr  = this.localDate.transform(this.formGroup.getRawValue().dateFrom);
            const dateToStr = this.localDate.transform(this.formGroup.getRawValue().dateTo);
            if (!dateFromStr && !dateToStr) return {name: 'emptyDates', params: {}}
            if (!dateToStr) return  {name: 'firstPicked', params: {dateFromStr: dateFromStr ?? ''}}
            if (!dateFromStr) return  {name: 'lastPicked', params: {dateToStr: dateToStr ?? ''}}

            return  {name: 'bothPicked', params: {dateFromStr: dateFromStr ?? '', dateToStr:  dateToStr ?? ''}}
          })
      ), {initialValue: {name: 'emptyDates', params: {}}}
  )


  protected firstCalendar = new CalendarService(this.today.getMonth(), this.today.getFullYear())
  protected secondCalendar = new CalendarService(this.today.getMonth() + 1, this.today.getFullYear())
  protected dateRange = new DateRange();
  protected shiftMonth(prev: boolean = false) {
    if (prev) {
      this.secondCalendar = this.firstCalendar;
      this.firstCalendar = new CalendarService(this.firstCalendar.month - 1, this.firstCalendar.year);
    } else {
      this.firstCalendar = this.secondCalendar;
      this.secondCalendar = new CalendarService(this.secondCalendar.month + 1, this.secondCalendar.year);
    }
  }


  constructor() {
    effect(() => {
      const mode = this.mode();
      mode === 'edit' ? this.setSelectedDates() : this.setDefaultDates();
      console.log(mode);
    });
  }
  setSelectedDates() {
    const trip = this.tripStore.selectedEntity();
    if (!trip) return;
    this.formGroup.setValue({location: trip.location, dateFrom: trip.dateFrom, dateTo: trip.dateTo});
    this.dateRange.pickDay(trip.dateFrom);
    this.dateRange.pickDay(trip.dateTo);
  }

  setDefaultDates() {
    const trips =  this.tripStore.entities();
    const tripsDateTo = trips.map(t=> t.dateTo.getTime());
    const dateFrom : Date = tripsDateTo.length > 0
        ? new Date(Math.max(...tripsDateTo)) :  new Date();

    const dateTo = moment(dateFrom).add(1, 'day').toDate();
    this.formGroup.setValue({location: '', dateFrom: dateFrom, dateTo: dateTo});
    this.dateRange.pickDay(dateFrom);
    this.dateRange.pickDay(dateTo);
  }


  protected closeTripForm() {
    this.dialog?.close();
  }

  protected saveTripForm() {
    // const tripId = this.tripStore.selectedEntityId();
    // if (!tripId) throw "Trip not selected";
    if (!this.formGroup.valid) return;

    const rawValue = this.formGroup.getRawValue();
    const value = {
      location: rawValue.location!,
      dateFrom: rawValue.dateFrom!,
      dateTo: rawValue.dateTo!
    }
    let tripId = this.tripStore.selectedEntityId();
    if (this.mode() === 'edit' && tripId) {
      this.tripStore.updateTrip(value, tripId)
    }
    if (this.mode() === 'new') {
      this.tripStore.addTrip(value);
    }
    this.closeTripForm();
  }

  protected pickLocation(locId: string) {

  }

  protected openMaps(loc: string) {

  }

  protected toggleSuggestions() {

  }

  protected deleteTrip() {

  }

  protected  get weekdays() {
    return Array.from({length: 7}, (_, i)=> `${moment().weekday(Math.min(i+1, 7))}`)
  }


  protected readonly months = months;

  protected pickDate(moment: Date) {
    this.dateRange.pickDay(moment)
    this.formGroup.controls.dateFrom.setValue(this.dateRange.firstPickedDate);
    this.formGroup.controls.dateTo.setValue(this.dateRange.lastPickedDate);
  }

  protected readonly sum = sum;
}

export type DatesLabel = {
  name: string, params: {
    dateFromStr?: string, dateToStr?: string
  }
}
