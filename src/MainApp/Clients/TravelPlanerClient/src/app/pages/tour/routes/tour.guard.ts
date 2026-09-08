import {CanActivateFn, Router} from "@angular/router";
import {inject} from "@angular/core";
import {AuthService} from "../../../services/auth-service";

export const TourAuth : CanActivateFn = () => {
    const auth = inject(AuthService);
    const router = inject(Router);
    return auth.IsAuthorized() ? true : router.createUrlTree(['/tour/create']);
}
