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
import {catchError, finalize, firstValueFrom, throwError} from "rxjs";
import {ProgressService} from "./services/progress-service";
import {progressInterceptor} from "./interceptors/progress-interceptor";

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
    provideClientHydration(),
    provideMomentDateAdapter(MY_DATE_FORMATS),
    UserClient,
    { provide: API_BASE_URL, useValue: "https://localhost:8051" },
    provideHttpClient(withInterceptors([progressInterceptor])),
    provideTranslocoScope('common', 'landing', 'start-group'),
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
      const langService = inject(LanguageService);
      return firstValueFrom(langService.resolveInitial());
    })
  ],
};

