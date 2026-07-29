export const APP_LANGS = ['en', 'vi'] as const;
export type AppLang = (typeof APP_LANGS)[number]

export const DEFAULT_LANG: AppLang = 'en';
export const LANG_STORAGE_KEY = 'tp.lang';

export const APP_LANG_DEFS = [{id:"en", label: "English"}, {id: "vi", label: "Tiếng Việt"}]

export function isAppLang(value: unknown): value is AppLang {
    return typeof value === 'string' && (APP_LANGS as readonly string[]).includes(value);
}
