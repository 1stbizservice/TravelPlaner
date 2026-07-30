import {ResolveFn, Router, Routes} from '@angular/router';
import {Landing} from "./pages/landing/landing";
import {StartGroup} from "./pages/start-group/start-group.component";
import {inject} from "@angular/core";
import {PasswordPolicyService} from "./services/password-policy-service";
import {StringPolicyResult} from "./api/generated-client";
import {AuthService} from "./services/auth-service";
import {Login} from "./pages/login/login/login";

export const routes: Routes = [
    { path: '', component: Landing },
    { path: 'start-group', component: StartGroup, resolve: { _: () => inject(PasswordPolicyService).load()}},
    { path: 'logout', canActivate: [() => {
            inject(AuthService).Logout();
            return inject(Router).parseUrl('/');   // UrlTree = redirect
        }], children: []},
    { path: 'login', component: Login, canActivate: [(route, state) => {
        const authService = inject(AuthService);
        return authService.AuthorState() == 'empty';
        }]}
];

