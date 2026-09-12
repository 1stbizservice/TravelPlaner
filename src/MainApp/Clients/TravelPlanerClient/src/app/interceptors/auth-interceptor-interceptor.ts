import {HttpErrorResponse, HttpInterceptorFn} from "@angular/common/http";
import {inject} from "@angular/core";
import {AuthService} from "../services/auth-service";
import {catchError, switchMap, throwError} from "rxjs";
import {API_BASE_URL} from "../api/generated-client";
import {Router} from "@angular/router";

export const authInterceptorInterceptor: HttpInterceptorFn = (req, next) => {

    if (!req.url.includes('/api/')) return next(req);
    const authService = inject(AuthService);
    const router = inject(Router);
         return  next(req)
          .pipe(
            catchError((err: HttpErrorResponse)=> {
                if (err.status === 403 && router.url.toLowerCase() !='/') {
                    console.log(router.url);
                    router.navigateByUrl('unauthorized').then();
                    return throwError(() => err);
                }
              if (err.status !== 401
                  || req.url.toLowerCase().includes('/api/user/login')
                  || req.url.toLowerCase().includes('/api/user/refresh')
                  || req.url.toLowerCase().includes('/api/user/logout')
              )
                return throwError(() => err);
              return authService.RefreshOnce().pipe(
                  switchMap((_) => {
                    return next(req);
                  }),
                  catchError((refreshErr : HttpErrorResponse) => {
                      if (refreshErr.status === 401) router.navigateByUrl('logout').then();

                    return throwError(() => refreshErr);
                  })
              );
            })
        )

};
