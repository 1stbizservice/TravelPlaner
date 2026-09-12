import {CanActivateFn, Router, Routes} from "@angular/router";
import {TourList} from "../components/tour-list/tour-list";
import {inject} from "@angular/core";
import {AuthService} from "../../../services/auth-service";
import {TourAuth} from "./tour.guard";
import {AuthGuard} from "../../../app.routes";

export const TOUR_ROUTES: Routes = [
    {
        path: '',
        canActivate: [AuthGuard],
        loadComponent: ()=> import('../components/group-browse/group-browse').then((m)=>m.GroupBrowse)
    },
    {
        path: 'create',
        loadComponent: ()=> import('../components/tour-create/tour-create').then((m)=>m.TourCreate)
    },
    {
        path: ':tourId',
        loadComponent: ()=> import('../components/tour-detail/tour-detail').then((m)=>m.TourDetail),
        providers: [

        ]
    },
]

