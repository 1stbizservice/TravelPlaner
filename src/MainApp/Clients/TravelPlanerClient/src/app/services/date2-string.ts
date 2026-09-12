import {inject, Service} from "@angular/core";
import {DateAdapter} from "@angular/material/core";

@Service()
export class Date2String {
    private adapter = inject(DateAdapter<Date>);

    private fmt = new Intl.DateTimeFormat(navigator.language, {
        day: '2-digit', month: '2-digit', year: 'numeric',
    });
    tryFormat(value: unknown): string | any {
        const d = this.toDate(value);
        return d ? this.fmt.format(d) : value;
    }
    private toDate(value: unknown): Date | null {
        if (value == null || value === '') return null;

        if (value instanceof Date) {
            return this.adapter.isValid(value) ? value : null;
        }

        if (typeof value === 'string' || typeof value === 'number') {
            const d = new Date(value);
            return isNaN(d.getTime()) ? null : d;
        }

        return null;
    }
}
