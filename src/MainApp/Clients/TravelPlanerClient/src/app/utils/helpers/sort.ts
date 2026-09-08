export type SortDir = 1 | -1;
export const byProp =
    <T, K extends keyof T>(key: K, dir: SortDir = 1) =>
        (a: T, b: T): number => compare(a[key], b[key]) * dir;

const compare = (x: unknown, y: unknown): number => {
    if (x == null || y == null) return x == null ? (y == null ? 0 : -1) : 1;
    if (typeof x === 'string') return x.localeCompare(y as string);
    if (x instanceof Date)     return x.getTime() - (y as Date).getTime();
    if (typeof x === 'boolean') return (+x) - (+(y as boolean));
    return (x as number) - (y as number);
};
