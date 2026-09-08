import {CanMatchFn, ResolveFn, Router, Routes} from '@angular/router';
import {Landing} from "./pages/landing/landing";
import {StartGroup} from "./pages/start-group/start-group.component";
import {inject} from "@angular/core";
import {PasswordPolicyService} from "./services/password-policy-service";
import {StringPoliciesDto} from "./api/generated-client";
import {AuthService} from "./services/auth-service";
import {Login} from "./pages/auth/forms/login/login";
import {Auth} from "./pages/auth/auth";
import {ProgressService} from "./services/progress-service";
import {translate} from "@jsverse/transloco";
import {finalize, map} from "rxjs";
import {UserService} from "./services/user-service";

export const AuthGuard: CanMatchFn = (route, state, currentSnapshot) => {
    console.log('running auth guard');
    const _authService = inject(AuthService);
    const _router = inject(Router);
    return _authService.Authenticate().pipe(map((value)=> {
        console.log(value);
        return value ? true : _router.parseUrl('/');
    }))

}

export const routes: Routes = [
    { path: '', component: Landing },
    {path: 'unauthorized',loadComponent: () => import('./pages/unauthorized/unauthorized').then(m=>m.Unauthorized)},
    { path: 'start-group', component: StartGroup},
    { path: 'logout', canMatch: [() => {
            const authService = inject(AuthService);
            const router =  inject(Router);
            const _progressService = inject(ProgressService);
            _progressService.setFreezeMessage(translate('auth.logout.onProcess'));
            _progressService.start();
            inject(AuthService).Logout()

            .subscribe({
                complete: ()=>{
                    _progressService.stop();
                    router.navigateByUrl('/').then()
                }
            });
            return  true;  // UrlTree = redirect
        }], children: []},
    {
        path: 'auth', component: Auth

    },
    {
        path: 'manage-trips', loadComponent: ()=> import('./pages/manage-trips/manage-trips').then(x=> x.ManageTrips),
        canMatch: [AuthGuard],
    },
    {
        path: 'tour', loadChildren: () => import('./pages/tour/routes/tour.routes').then(x=>x.TOUR_ROUTES)
    }
];

