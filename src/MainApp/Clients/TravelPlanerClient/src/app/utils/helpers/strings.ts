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

const TONE_MARKS = /[\u0300\u0301\u0303\u0309\u0323]/g;

export const normStr = (s: string): string =>
    s.normalize('NFD')
        // .replace(/[\u0300-\u036f]/g, '')
        // .replace(/[đĐ]/g, 'd')
        .replace(/\s+/g, ' ')
        .split(' ')
        .map(word => word.replace(TONE_MARKS, '').normalize('NFC') + (word.match(TONE_MARKS) ?? []).join(''))
        .join(' ')
        .trim()
        .toLowerCase();

export function parseNameTemplate(input: string, defaultStart: number): NameTemplate | null {
    let m = PLACEHOLDER.exec(input);
    if (!m) return null;                       // no placeholder — caller decides what that means

    const digits = m[1];                       // '' when the user left "{n}" as "{}"
    return {
        prefix: input.slice(0, m.index),
        suffix: input.slice(m.index + m[0].length),
        start: digits === '' ? defaultStart : Number(digits),
        pad: digits.length > 1 && digits.startsWith('0') ? digits.length : 0,
    };
}

export type NameTemplate = {
    prefix: string;
    suffix: string;   // anything after the placeholder
    start: number;
    pad: number;      // digit width, so "{01}" stays "01", "02"...
};

const PLACEHOLDER = /\{(\d*)\}/;


export function buildNames(t: NameTemplate, count: number): string[] {
    return Array.from({ length: count }, (_, i) => {
        const n = String(t.start + i);
        return t.prefix + (t.pad ? n.padStart(t.pad, '0') : n) + t.suffix;
    });
}

export async function hashObject(data: Object): Promise<string> {
    const encoder = new TextEncoder();
    const encodedData = encoder.encode(JSON.stringify(data));
    const hashBuffer = await  crypto.subtle.digest('sha-1', encodedData);
    const hashArray = Array.from(new Uint8Array(hashBuffer));
    return hashArray.map(b => b.toString(16).padStart(2, '0')).join('');
}


