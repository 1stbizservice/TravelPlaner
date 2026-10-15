import {CanActivateFn, CanMatchFn, Router, Routes} from "@angular/router";
import {inject} from "@angular/core";
import {AuthService} from "../../../services/auth-service";
import {TourAuth} from "./tour.guard";
import {AuthGuard} from "../../../app.routes";
import {TourStore} from "../clapp/tour.store";
import {map} from "rxjs";
import {GroupStore} from "../clapp/group.store";
import {TripStore} from "../clapp/trip.store";
import {RoomStore} from "../clapp/room.store";
import {TourEditorStore} from "../clapp/tour.editor.store";

export const GroupScopeGuard: CanMatchFn = (route, state, currentSnapshot) => {
    const groupStore = inject(GroupStore);
    const _router = inject(Router);
    return groupStore.selectedEntityId() ? true :  _router.parseUrl('tour');
}
export const TourScopeGuard: CanMatchFn = (route, state, currentSnapshot) => {
    const tourStore = inject(TourStore);
    const _router = inject(Router);
    return tourStore.selectedEntityId() ? true :  _router.parseUrl('tour/tours');
}

export const TOUR_ROUTES: Routes = [
    {
        path: '',
        canActivate: [],
        loadComponent: ()=> import('../components/browse/group-browse/group-browse').then((m)=>m.GroupBrowse)
    },
    {
        path: 'tours',
        canActivate: [ GroupScopeGuard ],
            providers: [TourStore],
        children: [
            {
                path: '',      loadComponent: ()=> import('../components/browse/tour-browse/tour-browse').then((m)=>m.TourBrowse),

            },
            {
                path: 'trips', loadComponent: ()=> import('../components/editor/tour-editor/tour-editor').then((m)=>m.TourEditor),
                providers: [ TourEditorStore],


            }
        ]
    },

]

