import { DestroyRef, Directive, ElementRef, afterNextRender, inject, input } from '@angular/core';

/**
 * Fades the edges of a scrolling element, only on the side that has more content.
 *
 *   <div class="tp-scroller__track" tpEdgeFade>…</div>      horizontal (default)
 *   <div class="tp-u-scroll-y" tpEdgeFade="y">…</div>        vertical
 *
 * The fade is a mask on the element itself, so it works on any ground (flat, glass, aurora).
 * It updates on scroll, host resize and content resize/add/remove, so it
 * appears or disappears as the window changes size.
 * Size: override --tp-directives-size on the element.
 *
 * Classes are toggled directly (no signals, no change detection per scroll frame).
 */
@Directive({
    selector: '[tpEdgeFade]',
    standalone: true,
    host: {
        class: 'tp-edge-fade',
        '[class.tp-edge-fade--y]': "axis() === 'y'",
    },
})
export class EdgeFadeDirective {
    readonly axis = input('x' as 'x' | 'y', {
        alias: 'tpEdgeFade',
        transform: (v: '' | 'x' | 'y') => (v === 'y' ? 'y' : 'x'),
    });

    private readonly el: HTMLElement = inject(ElementRef).nativeElement;

    constructor() {
        const destroyRef = inject(DestroyRef);

        afterNextRender(() => {
            let frame = 0;
            const schedule = () => {
                if (!frame) frame = requestAnimationFrame(() => { frame = 0; this.update(); });
            };

            console.log('fading');
            const ro = new ResizeObserver(schedule);
            const observeChildren = () => { for (const c of Array.from(this.el.children)) ro.observe(c); };
            ro.observe(this.el);
            observeChildren();

            const mo = new MutationObserver(() => { observeChildren(); schedule(); });
            mo.observe(this.el, { childList: true });

            this.el.addEventListener('scroll', schedule, { passive: true });
            this.update();

            destroyRef.onDestroy(() => {
                cancelAnimationFrame(frame);
                ro.disconnect();
                mo.disconnect();
                this.el.removeEventListener('scroll', schedule);
            });
        });
    }

    private update(): void {
        const el = this.el;
        const y = this.axis() === 'y';
        // abs() handles RTL, where scrollLeft runs negative
        const pos = Math.abs(y ? el.scrollTop : el.scrollLeft);
        const max = (y ? el.scrollHeight - el.clientHeight : el.scrollWidth - el.clientWidth);
        el.classList.toggle('is-fade-start', pos > 1);
        el.classList.toggle('is-fade-end', max - pos > 1);
    }
}
