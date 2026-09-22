import {Component, computed, inject, signal} from "@angular/core";
import {TranslocoDirective} from "@jsverse/transloco";
import {ListingPage, LPSort, LPStat} from "../../layouts/listing-page/listing-page";
import {TourStore} from "../../../clapp/tour.store";
import { LocalDatePipe} from "../../../../../services/date2-string";
import {GroupFilterFields, GroupSort} from "../../../cldomain/group.repo";
import {TourFilterFields, TourSortCategory} from "../../../cldomain/tour.repo";
import {buildFilter, sortOptions} from "../../../../../utils/types/type-pivoter";
import {filterStr, FilterValue} from "../../../cldomain/tour.service";
import {TourStatus} from "../../../cldomain/tour.model";
import {ActivatedRoute, Router} from "@angular/router";
import {Card} from "../../layouts/card/card";

@Component({
  selector: "app-tour-browse",
    imports: [
        TranslocoDirective,
        ListingPage,
        Card,
        LocalDatePipe
    ],
  providers: [LocalDatePipe],

  templateUrl: "./tour-browse.html",
  styleUrl: "./tour-browse.scss",
})
export class TourBrowse {
  protected readonly tourStore = inject(TourStore);
  protected readonly localDate = inject(LocalDatePipe);
  protected readonly tourFilters = TourFilterFields;
  protected readonly tourSorts: LPSort[] = sortOptions(TourSortCategory);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);


  protected setCriteria($event: { filters: Record<string, FilterValue>; sorts: string }) {
    if ( !this.tourStore.Sorts().includes($event.sorts))  this.tourStore.setSorts([$event.sorts]);
    this.tourStore.setFilter(
        buildFilter( TourFilterFields, $event.filters)
    )
  }

  protected openTripPage(tourId: string, e: MouseEvent) {
    e.stopPropagation();
    this.tourStore.setSelectedEntityId(tourId);
    this.router.navigate(['trips'], {relativeTo: this.route}  ).then();
  }


  protected readonly TourStatus = TourStatus;
  protected view: string = 'cards';

}
