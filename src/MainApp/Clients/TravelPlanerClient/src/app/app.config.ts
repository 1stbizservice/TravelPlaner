import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  isDevMode, provideAppInitializer, inject,
} from "@angular/core";
import { provideRouter } from "@angular/router";

import { routes } from "./app.routes";
import { provideClientHydration } from "@angular/platform-browser";
import { API_BASE_URL, UserClient } from "./api/generated-client";
import { provideMomentDateAdapter } from "@angular/material-moment-adapter";
import {HttpInterceptorFn, provideHttpClient, withInterceptors} from "@angular/common/http";
import { TranslocoHttpLoader } from "./transloco-loader";
import {provideTransloco, provideTranslocoScope} from "@jsverse/transloco";
import {APP_LANG_DEFS, DEFAULT_LANG} from "./utils/constants/i18n";
import {LanguageService} from "./services/language-service";
import {catchError, finalize, firstValueFrom, mergeMap, of, switchMap, throwError} from "rxjs";
import {ProgressService} from "./services/progress-service";
import {progressInterceptor} from "./interceptors/progress-interceptor";
import {MAT_FORM_FIELD_DEFAULT_OPTIONS} from "@angular/material/form-field";
import {authInterceptorInterceptor} from "./interceptors/auth-interceptor-interceptor";
import {AuthService} from "./services/auth-service";
import {PasswordPolicyService} from "./services/password-policy-service";

export const MY_DATE_FORMATS = {
  parse: {
    dateInput: "DD/MM/YYYY",
  },
  display: {
    dateInput: "DD/MM/YYYY",
    monthYearLabel: "MMMM YYYY",
    dateA11yLabel: "LL",
    monthYearA11yLabel: "MMMM YYYY",
  },
};
export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideMomentDateAdapter(MY_DATE_FORMATS),
    UserClient,
    { provide: API_BASE_URL, useValue: "" },
    { provide: MAT_FORM_FIELD_DEFAULT_OPTIONS, useValue: { appearance: 'outline', floatLabel: 'always',subscriptSizing: 'dynamic'}},
    provideHttpClient(withInterceptors([progressInterceptor, authInterceptorInterceptor])),
    provideTranslocoScope('common', 'landing', 'start-group', 'auth'),
    provideTransloco({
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
    }),
    provideAppInitializer(()=> {
      const _langService = inject(LanguageService);
      const _authService = inject(AuthService);
      const _passwordPolicyService = inject(PasswordPolicyService);

      return firstValueFrom(
          _langService.resolveInitial().pipe(catchError(()=> of(null))));
    })
  ],
};

