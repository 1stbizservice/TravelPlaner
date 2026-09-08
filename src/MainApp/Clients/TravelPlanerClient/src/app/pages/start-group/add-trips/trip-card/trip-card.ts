import {Component, computed, input, output} from "@angular/core";
import {MatButtonModule} from "@angular/material/button";
import {ToggleDirective} from "../../../../directives/toggle-directive";
import {MatIconModule} from "@angular/material/icon";
import {TranslocoDirective} from "@jsverse/transloco";
import {injectDateTransfer, stringAgg} from "../../../../utils/helpers/validateString";
import {Moment} from "moment";
import {MemberData, TripData} from "../../../../services/trips/trips-service";

@Component({
  selector: "clapp-trip-card",
  imports: [MatButtonModule, ToggleDirective, MatIconModule, TranslocoDirective],
  templateUrl: "./trip-card.html",
  styleUrl: "./trip-card.scss",
})
export class TripCard {
  public Trip  = input.required<TripData>();
  public isSelected = input.required<boolean>();

  protected onDeleteClick = output<TripData>();
  public Rooms = computed(()=>this.Trip().roomsBreakDown.length);
  public Members = computed(()=> {
    const roomsBreakDown = this.Trip().roomsBreakDown;
    return roomsBreakDown.reduce<Set<MemberData>>((acc, cur)=> {
      cur.members.forEach(m=>acc.add(m));
      return acc;
    },new Set<MemberData>()).size;

  })
  private readonly DateFrom = injectDateTransfer(computed(()=> this.Trip().dateFrom?.toDate() ?? null));
  private readonly DateTo = injectDateTransfer(computed(()=> this.Trip().dateTo?.toDate() ?? null));

  public DateFromTo = computed(()=> this.DateFrom() + '-' + this.DateTo());
  public Nights = computed(()=>{
    let nDayFrom =  this.Trip().dateFrom?.toDate().getTime() ?? 0;
    let nDayTo = this.Trip().dateTo?.toDate().getTime() ?? 0;
    if (nDayFrom == nDayTo || nDayFrom == 0 || nDayTo == 0) return  0;
    return (nDayTo -nDayFrom )   / 86400000;
  })
public RoomDetails = computed(()=>this.Trip().roomsBreakDown)

  protected readonly stringAgg = stringAgg;
}
