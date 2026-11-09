import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  isDevMode, provideAppInitializer, inject, effect,
} from "@angular/core";
import { provideRouter } from "@angular/router";
import { provideDateFnsAdapter } from '@angular/material-date-fns-adapter';
import {enGB, enUS} from 'date-fns/locale';

import { routes } from "./app.routes";
import { provideClientHydration } from "@angular/platform-browser";
import {API_BASE_URL, GroupClient, TourClient, UserClient} from "./api/generated-client";
import localeVi from '@angular/common/locales/vi';

import {HttpInterceptorFn, provideHttpClient, withInterceptors} from "@angular/common/http";
import { TranslocoHttpLoader } from "./transloco-loader";
import {provideTransloco, provideTranslocoScope} from "@jsverse/transloco";
import {APP_LANG_DEFS, DEFAULT_LANG} from "./utils/constants/i18n";
import {LanguageService} from "./services/language-service";
import {catchError, finalize, firstValueFrom, mergeMap, of, switchMap, tap, throwError} from "rxjs";
import {ProgressService} from "./services/progress-service";
import {progressInterceptor} from "./interceptors/progress-interceptor";
import {MAT_FORM_FIELD_DEFAULT_OPTIONS} from "@angular/material/form-field";
import {authInterceptorInterceptor} from "./interceptors/auth-interceptor-interceptor";
import {AuthService} from "./services/auth-service";
import {PasswordPolicyService} from "./services/password-policy-service";
import {MAT_DATE_LOCALE} from "@angular/material/core";
import {RosterStore} from "./pages/tour/clapp/members-roster.store";
import {ApiGroupRepo, GroupRepo, GroupSort} from "./pages/tour/cldomain/group.repo";
import {GroupStore} from "./pages/tour/clapp/group.store";
import {registerLocaleData} from "@angular/common";
import {ApiTourRepo, TourRepo} from "./pages/tour/cldomain/tour.repo";
import {ApiTripRepo, TripRepo} from "./pages/tour/cldomain/trip.repo";

export const MY_DATE_FORMATS = {
  parse: {
    dateInput: ['dd/MM/yyyy', 'd/M/yyyy', 'ddMMyyyy'],
  },
  display: {
    dateInput: "dd/MM/yyyy",
    monthYearLabel: "MMMM yyyy",
    dateA11yLabel: "LL",
    monthYearA11yLabel: "MMMM yyyy",
  },
};
registerLocaleData(localeVi)

export const translocoProvider = provideTransloco({
      config: {

        availableLangs: APP_LANG_DEFS,
        defaultLang: DEFAULT_LANG,
        fallbackLang: DEFAULT_LANG,
        reRenderOnLangChange: true,
        missingHandler: {
          allowEmpty: true,
          useFallbackTranslation: true,
          logMissingKey: isDevMode(),
        },
        flatten: { aot: !isDevMode() },
        prodMode: !isDevMode(),
      },
      loader: TranslocoHttpLoader,
    })

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideDateFnsAdapter(MY_DATE_FORMATS),
    { provide: MAT_DATE_LOCALE, useValue: enGB },
    UserClient,
      TourClient,
      GroupClient,
    { provide: localeVi, useValue: 'vi' },
    { provide: API_BASE_URL, useValue: "" },
    { provide: MAT_FORM_FIELD_DEFAULT_OPTIONS, useValue: { appearance: 'outline', floatLabel: 'always',subscriptSizing: 'dynamic'}},
    { provide: TourRepo, useClass: ApiTourRepo },
    { provide: TripRepo, useClass: ApiTripRepo },
    { provide: GroupRepo, useClass: ApiGroupRepo },
    provideHttpClient(withInterceptors([progressInterceptor, authInterceptorInterceptor])),
    provideTranslocoScope('common', 'landing', 'start-group', 'auth', 'layout', 'group', 'tour', 'trip', 'calendar'),
    translocoProvider,
    provideAppInitializer(()=> {
      const _langService = inject(LanguageService);
      const _authService = inject(AuthService);
      const groupStore = inject(GroupStore);
      const rosterStore = inject(RosterStore);
      _authService.Authenticate().subscribe()
      effect(() => {
        const isAuthorized = _authService.IsAuthorized();
        if (isAuthorized) {
          groupStore.reloadAll();
        }
      });
      return firstValueFrom(
          _langService.resolveInitial().pipe(catchError(()=> of(null))));
    })

  ],
};

