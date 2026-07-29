import { HttpInterceptorFn } from "@angular/common/http";
import {inject} from "@angular/core";
import {ProgressService} from "../services/progress-service";
import {catchError, finalize, throwError} from "rxjs";


export const progressInterceptor: HttpInterceptorFn = (req,next) => {
  const progressService = inject(ProgressService);
  progressService.start();
  let error = false;
  return next(req).pipe(
      catchError((err, caught) => {
        error = true;
        return throwError(() => err);
      }),
      finalize(() => {
        progressService.stop(error);
      })
  )
}


