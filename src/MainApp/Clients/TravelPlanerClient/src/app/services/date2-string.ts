// local-date.service.ts
import {Injectable, inject, Service, Pipe, ChangeDetectorRef, PipeTransform} from '@angular/core';
import {takeUntilDestroyed, toSignal} from '@angular/core/rxjs-interop';
import { TranslocoService } from '@jsverse/transloco';

type DateFmt = { locale: string; options: Intl.DateTimeFormatOptions };

const DATE_FORMATS: Record<string, DateFmt> = {
    en: { locale: 'en-US', options: { month: 'short', day: 'numeric', year: 'numeric' } }, // Jul 3, 2026
    vi: { locale: 'vi-VN', options: { day: '2-digit', month: '2-digit', year: 'numeric' } }, // 03/07/2026
};
const FALLBACK = DATE_FORMATS['en'];

@Service()
export class LocalDateService {
    private transloco = inject(TranslocoService);
    private formatters = new Map<string, Intl.DateTimeFormat>();

    /** Reactive active language — use inside computed() to auto-update */
    readonly lang = toSignal(this.transloco.langChanges$, {
        initialValue: this.transloco.getActiveLang(),
    });

    /** Format using the current language (or an explicit one) */
    format(value: unknown, lang: string = this.transloco.getActiveLang()): string {
        const d = toDate(value);
        return d ? this.getFormatter(lang).format(d) : String(value ?? '');
    }

    private getFormatter(lang: string): Intl.DateTimeFormat {
        let f = this.formatters.get(lang);
        if (!f) {
            const { locale, options } = DATE_FORMATS[lang] ?? FALLBACK;
            f = new Intl.DateTimeFormat(locale, options);
            this.formatters.set(lang, f);
        }
        return f;
    }
}

function toDate(value: unknown): Date | null {
    if (value == null || value === '') return null;
    if (value instanceof Date) return isNaN(value.getTime()) ? null : value;
    if (typeof value === 'string' || typeof value === 'number') {
        const d = new Date(value);
        return isNaN(d.getTime()) ? null : d;
    }
    return null;
}


@Pipe({ name: 'localDate', pure: false })
export class LocalDatePipe implements PipeTransform {
    private svc = inject(LocalDateService);
    private lastValue: unknown;
    private lastLang = '';
    private lastResult: string | null = null;

    constructor() {
        const cdr = inject(ChangeDetectorRef);
        inject(TranslocoService).langChanges$
            .pipe(takeUntilDestroyed())
            .subscribe(() => cdr.markForCheck());
    }

    transform(value: unknown): string | null {
        const lang = this.svc.lang();
        if (value === this.lastValue && lang === this.lastLang) return this.lastResult;
        this.lastValue = value;
        this.lastLang = lang;
        return (this.lastResult = this.svc.format(value, lang));
    }
}
