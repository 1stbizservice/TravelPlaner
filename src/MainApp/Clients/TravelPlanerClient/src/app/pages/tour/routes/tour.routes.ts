import {CanActivateFn, Router, Routes} from "@angular/router";
import {TourList} from "../components/tour-list/tour-list";
import {inject} from "@angular/core";
import {AuthService} from "../../../services/auth-service";
import {TourAuth} from "./tour.guard";

export const TOUR_ROUTES: Routes = [
    {
        path: '',
        canActivate: [TourAuth],
        loadComponent: ()=> import('../components/tour-list/tour-list').then((m)=>m.TourList)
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

