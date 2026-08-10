export function safeReturnUrl(url: string, defaultUrl='/') {
    if (url === '') return defaultUrl;
    return /^\/(?!\/)/.test(url) ? url : defaultUrl;
}
