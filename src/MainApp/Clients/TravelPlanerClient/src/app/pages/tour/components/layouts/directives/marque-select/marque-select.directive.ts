import {DestroyRef, Directive, ElementRef, inject, input, output, Renderer2, signal} from "@angular/core";
import {MarqueItem} from "./marque-item";

interface Point { x: number; y: number; }
interface SelectSession {anchorId: string | null, select: boolean,  touched: ReadonlySet<string> }
interface MarqueBox { left: number, top: number, right: number, bottom : number}
interface MarqueItemData extends  MarqueBox{
   id: string
}

@Directive({
  selector: "div[appMarqueContainer]",
  host: {
    '[style.user-select]' : 'disabled() ? null : "none"',
    '[style.touch-action]' : 'disabled() ?null : "none" ',
    '[style.overflow]' : '"auto"',
    '[style.position]': '"relative"'


  }
})
export class MarqueSelect {

  readonly selected = input.required<ReadonlySet<string>>();
  readonly disabled = input(false);
  readonly commit = output<{ids: ReadonlySet<string>, stateSelect: boolean}>();
  private readonly container = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement
  private readonly marque: HTMLElement;
  private unlisten: Array<() => void> = [];

  private anchor : Point | null = null;
  private point  : Point | null = null;
  private lastClient: Point | null = null;
  private readonly session = signal<SelectSession | null>(null);
  private readonly marqueItems : Set<MarqueItem> = new Set([]);
  private itemData : MarqueItemData[] = [];
  private readonly destroyRef = inject(DestroyRef);

  registerItem(item: MarqueItem) {
    this.marqueItems.add(item);
  }
  unregisterItem(item: MarqueItem) {

    this.marqueItems.delete(item);
  }

  computeMarqueItemData(item: MarqueItem) : MarqueItemData {
    const c  = this.container;
    const cr = c.getBoundingClientRect();
    const originX = cr.left + c.clientLeft - c.scrollLeft;   // viewport x of content (0,0)
    const originY = cr.top  + c.clientTop  - c.scrollTop;
    const r = item.element.getBoundingClientRect();

    return  {
      id: item.id(), left: r.left - originX, top: r.top - originY,right: r.right - originX, bottom: r.bottom - originY,
    };
  }


  constructor(private readonly renderer: Renderer2) {
    this.marque = this.createMarque();
  }
  private createMarque() {
    const marque = this.renderer.createElement('div');
    this.renderer.addClass(marque ,'marquee');
    this.renderer.setAttribute(marque, 'aria-hidden', 'true');
    this.renderer.setStyle(marque, 'position', 'absolute');
    this.renderer.setStyle(marque, 'pointer-events', 'none');
    this.renderer.setStyle(marque, 'box-sizing', 'border-box');
    this.renderer.setStyle(marque, 'display', 'none');

    this.renderer.appendChild(this.container, marque );
    this.destroyRef.onDestroy(()=> {
      this.renderer.removeChild(this.container, marque)
    })
    return marque;
  }

  private paintMarque(box: MarqueBox | null) {
    const marqueEl = this.marque;
    if (!box) {
      this.renderer.setStyle(marqueEl, 'display', 'none');
      return;
    }
    const width = box.right - box.left;
    const bottom = box.bottom - box.top;
    this.renderer.setStyle(marqueEl, 'display', 'block');
    this.renderer.setStyle(marqueEl, 'left', `${box.left}px`);
    this.renderer.setStyle(marqueEl, 'top', `${box.top}px`);
    this.renderer.setStyle(marqueEl, 'width', `${width}px`);
    this.renderer.setStyle(marqueEl, 'height', `${bottom}px`);

  }

  isChecked(id: string): boolean {
    const s = this.session();
    const baseSelected = this.selected().has(id)
    if (!s) return baseSelected;
    return s.touched.has(id) ? s.select : baseSelected;
  }

  onMove(e: PointerEvent) {
    if (!this.anchor || !this.session() || this.disabled()) return;
    this.point = this.toLocal(e.clientX, e.clientY);
    this.lastClient = {x: this.point.x, y: this.point.y};

    this.beginSelect();
  }

  onScroll() {
    if (! this.lastClient || !this.session() || this.disabled()) return;
    this.point = this.toLocal(this.lastClient.x, this.lastClient.y);
    this.lastClient = {x: this.point.x, y: this.point.y};
    this.beginSelect();
  }
  onCancel() {
   this.finish();
  }
  onUp(e: PointerEvent) {
    if (this.container.hasPointerCapture(e.pointerId))  {this.container.releasePointerCapture(e.pointerId);}
    const session = this.session();
    if (session) {
      this.commit.emit({ids: session.touched, stateSelect: session.select})
    }
    this.finish();
  }

  private finish() {
    this.unlisten.forEach(off => off());
    this.unlisten = this.itemData = [];
    this.anchor = this.point = this.lastClient = null;
    this.session.set(null);
    this.paintMarque(null);
  }

  private beginSelect() {
    const  box = this.calculateBox();
    this.paintMarque(box);
    const session = this.session();
    if (!box || !session) return;
    this.calculateCollision(box);

  }

  private calculateBox() : MarqueBox | null {
    const anchor = this.anchor;
    const point = this.point;
    if (!anchor || !point) {
      return null
    }
    const aX = anchor.x;
    const aY = anchor.y;
    const pX = point.x;
    const pY = point.y;
    const left = Math.min(aX, pX);
    const top = Math.min(aY, pY);
    const width = Math.abs(pX-aX);
    const height = Math.abs(pY-aY);
    return {
      left, top, right: left + width, bottom: height + top
    }
  }

  private static readonly IGNORE =
      'button, a[href], input, select, textarea, [role="button"], ' +
      '[contenteditable]:not([contenteditable="false"]), [data-marque-ignore]';

  onDown(e: PointerEvent, id: string) {
    if (e.target instanceof Element) {
      const hit = e.target.closest(MarqueSelect.IGNORE);
      if (hit && (e.currentTarget as Element).contains(hit)) return;
    }
    if (e.button !== 0 || !e.isPrimary || this.disabled()) return;
    this.anchor = this.toLocal(e.clientX, e.clientY);
    this.container.setPointerCapture(e.pointerId);
    const selectState = !this.selected().has(id)
    this.itemData = [...this.marqueItems].map(item =>  this.computeMarqueItemData(item));
    this.session.set( {
      anchorId: id, select: selectState, touched: new Set([id])
    });
    this.container.setPointerCapture(e.pointerId);
    this.listen();

  }

  private listen() {
    const on = <K extends keyof HTMLElementEventMap>(type: K, fn: (ev: HTMLElementEventMap[K]) => void) =>
        this.renderer.listen(this.container, type, fn);
    this.unlisten = [
      on('pointermove',        ev => this.onMove(ev)),
      on('pointerup',          ev => this.onUp(ev)),
      on('pointercancel',      () => this.onCancel()),
      on('lostpointercapture', (ev) => this.onUp(ev)),
      on('scroll',             () => this.onScroll()),
    ];
  }


  private calculateCollision(box: MarqueBox) {
    this.itemData.forEach((item) => {
      const hCheck = box.right < item.left || item.right < box.left;
      const vCheck = box.top > item.bottom || item.top > box.bottom;
      const collided = !hCheck && !vCheck;
      this.setSelection(item, collided)
    });
  }

  setSelection(item: MarqueItemData, collided : boolean) {
    const session = this.session();
    if (session) {
      const itemId = item.id;
      const setItem = new Set([itemId]);
      if ( (session.touched.has(itemId) && collided) || (!session.touched.has(itemId) && !collided) ) return;
      const touched = collided ? session.touched.union(setItem) : session.touched.difference(setItem);
      this.session.set({...session, touched: touched});
    }
  }

  private toLocal(clientX: number, clientY: number) {
    const pX =clientX; const pY = clientY;
    const gridEL = this.container;
    const gridRect = gridEL.getBoundingClientRect();
    const relativeX = gridEL.scrollLeft + this.clamp( (pX - gridEL.clientLeft - gridRect.left ), 0, gridEL.clientWidth) ;
    const relativeY = gridEL.scrollTop +  this.clamp((pY - gridEL.clientTop - gridRect.top), 0, gridEL.clientHeight );
    return {
      x: relativeX, y: relativeY
    } as Point
  }
  private clamp(v: number, min: number, max: number) {
    return Math.max(Math.min(v, max) , min)
  }


}
