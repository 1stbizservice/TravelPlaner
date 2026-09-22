import {inject, Injector, Service} from "@angular/core";
import {Dialog} from "@angular/cdk/dialog";
import {Overlay} from "@angular/cdk/overlay";
import {GroupMemberBrowse} from "../pages/tour/components/browse/group-member-browse/group-member-browse";

@Service()
export class SidePanelDrawer {
    private  readonly  dialog = inject(Dialog);
    private readonly overlay = inject(Overlay);

    open(e: MouseEvent, injector: Injector, component: any) {
        const rect = (e.currentTarget as HTMLElement).getBoundingClientRect();
        const originX = e.clientX || rect.left + rect.width / 2
        const side = originX < window.innerWidth / 2 ? 'end' : 'start';
        const position = this.overlay.position().global().top('0');
        side === 'end' ? position.right('0') : position.left('0');
        return this.dialog.open(component, {
            injector: injector,
            positionStrategy: position,
            scrollStrategy: this.overlay.scrollStrategies.noop(),
            panelClass: ['tp-drawer', `tp-drawer--${side}`],
            backdropClass: 'tp-drawer-backdrop',


            restoreFocus: true,
        });
    }
}
