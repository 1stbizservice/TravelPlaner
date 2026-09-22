import {computed, inject, Signal} from "@angular/core";
import moment, { Moment } from 'moment';
import {TranslocoService} from "@jsverse/transloco";
import {toSignal} from "@angular/core/rxjs-interop";

export function safeReturnUrl(url: string, defaultUrl='/') {
    if (url === '') return defaultUrl;
    return /^\/(?!\/)/.test(url) ? url : defaultUrl;
}
export function stringAgg(arr: string[]): string {
    return arr.join(',').replace(/,\s*$/, '');
}
const SHORT_DATE_FORMAT: Record<string,string> = {
    en: 'MMM D, YYYY',
    vi: 'D [thg] M, YYYY'
}
export function  injectDateTransfer(date: Signal<Date | Moment | string | null>, keepYear = false) {
    const _transLoco = inject(TranslocoService);
    const l = toSignal(_transLoco.langChanges$, {initialValue: 'en'});
    return computed(()=>{
        const value = date();
        if (!value) return '';
        let fmt = SHORT_DATE_FORMAT[l()] ?? SHORT_DATE_FORMAT['en'];
        const yyyy = new Date().getUTCFullYear();
        if (yyyy == moment(value).year() && !keepYear) {
            fmt = fmt.slice(0, -6);
        }
        return  moment(value).locale(l()).format(fmt);
    })
}


export const normStr = (s: string): string =>
    s.normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/[đĐ]/g, 'd')
        .replace(/\s+/g, ' ')     // collapse runs, and \s covers U+00A0
        .trim()
        .toLowerCase();
