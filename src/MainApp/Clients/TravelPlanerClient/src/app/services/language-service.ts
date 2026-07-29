import {inject, Service, signal} from "@angular/core";
import {getBrowserLang, LangDefinition, TranslocoService} from "@jsverse/transloco";
import {APP_LANGS, AppLang, DEFAULT_LANG, isAppLang, LANG_STORAGE_KEY} from "../utils/constants/i18n";

@Service()
export class LanguageService {
    private transloco = inject(TranslocoService);
    private readonly _currentLang = signal<AppLang>(DEFAULT_LANG);
    public readonly currentLang = this._currentLang.asReadonly();
    public readonly supportedLangs : LangDefinition[] = this.transloco.config.availableLangs.map(x=> x as LangDefinition);

    resolveInitial() {
        try {
            let defaultLang = localStorage.getItem(LANG_STORAGE_KEY) ?? getBrowserLang();
            if (isAppLang(defaultLang)) {
                this.set(defaultLang);
            }
            else {
                this.set(DEFAULT_LANG);
            }
        } catch {}
        return this.transloco.load(this._currentLang())
    }

    set(lang: AppLang) {
        this.transloco.setActiveLang(lang);
        this._currentLang.set(lang);
        localStorage.setItem(LANG_STORAGE_KEY, lang);
    }
}
