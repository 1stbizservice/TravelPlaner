import {
  Component,
  computed, DestroyRef,
  effect,
  ElementRef,
  inject,
  input,
  output,
  signal,
  viewChild,
  viewChildren
} from "@angular/core";
import {TranslocoDirective} from "@jsverse/transloco";
import {GroupMember} from "../../../../../cldomain/group.model";
import {Room } from "../../../../../cldomain/tour.model";
import {normStr} from "../../../../../../../utils/helpers/strings";
import {NgTemplateOutlet} from "@angular/common";
import {clamp, isEqual} from "lodash";
import {ToggleDirective} from "../../../../../../../directives/toggle-directive";
import {CdkTrapFocus} from "@angular/cdk/a11y";
import {FormControl, ReactiveFormsModule, Validators} from "@angular/forms";
import {form} from "@angular/forms/signals";
import {debounceTime, distinctUntilChanged, filter, Subject, takeUntil} from "rxjs";
import {takeUntilDestroyed} from "@angular/core/rxjs-interop";
import {withMemberMoves} from "../../../../../cldomain/tour.service";

@Component({
  selector: "app-rooms-paste-panel",
  imports: [
    TranslocoDirective,
    NgTemplateOutlet,
    ToggleDirective,
    CdkTrapFocus,
    ReactiveFormsModule
  ],
  templateUrl: "./rooms-paste-panel.html",
  styleUrl: "./rooms-paste-panel.scss",
})
export class RoomsPastePanel {

  protected stage = viewChild<ElementRef<HTMLElement>>('stage');
  Members = input.required<GroupMember[]>();
  Rooms = input.required<Room[]>();
  protected closed = output();
  finish = output<Room[]>()
  private lastValue : Room[] = [];
  protected formControl = new FormControl('', {validators: [Validators.required]})
  protected readonly rows = signal<RoomRow[]>([]);
  protected active = signal<number | null>(null);
  protected pinned = signal<number | null>(null);
  protected isPinned = computed(()=> this.pinned() !== null);
  protected pasteSummary  = computed(()=> this.summarizePaste(this.rows()))


  protected invalids = signal<{ notInGroup : string[], duplicateMember: string [] } | null>(null);
  protected noteRow = computed(()=>{
    const rows = this.rows();
    const index = this.isPinned() ? this.pinned() : this.active();

    if (rows.length && index !== null) {
      return rows[index];
    }
    return  null;
  })
  private destroy = inject(DestroyRef)


  private tapCount = 0;
  protected tempRoomsToAdd : Room[] = [];
  constructor() {
    this.formControl.valueChanges.pipe(
        filter(value=> value !== null),
        debounceTime(300),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroy),
    ).subscribe(value=> this.onInput(value!));
    effect(() => {
      const rooms = this.Rooms();
      const rosters = this.Members();
      const text = this.formControl.getRawValue() ?? '';
      this.lastValue = [];
      this.onInput(text);
    });
  }


  protected onInput(value: string) {
    const result = this.parsePastedRooms(value, this.Members(), this.Rooms());
    const previewRows =  this.buildPreviewRows(result.rooms, this.Rooms(), this.Members() );
    this.rows.set(previewRows);
    this.invalids.set(result.invalid);
    this.tempRoomsToAdd = result.rooms;

  }


  protected apply() {
    if (isEqual(this.lastValue, this.tempRoomsToAdd)) return;
    this.lastValue = [...this.tempRoomsToAdd];
    this.finish.emit(this.tempRoomsToAdd);

  }
  private summarizePaste(rows: readonly RoomRow[]): PasteSummary {
    const s: PasteSummary = { rooms: rows.length, created: 0, people: 0, move: 0, stay: 0, new: 0 };
    for (const r of rows) {
      if (r.Room.status ==='new') s.created++;
      for (const m of r.Members) {
        s.people++;
        s[m.status]++;
      }
    }
    return s;
  }

  private parsePastedRooms(
      text: string,
      groupMembers: readonly GroupMember[],
      currentRooms: readonly Room[],
  ): PastedRoomsResult {
    const rooms: Room[] = [];
    const notInGroup: string[] = [];
    const duplicateMember: string[] = [];
    const claimed = new Set<string>();
    for (const line of (text ?? '').split(LINE_SPLIT)) {
      const [roomCell, ...cells] = line.split(CELL_SPLIT).map(normStr);
      if (!roomCell) continue;

      let room = rooms.find(r => normStr(r.name) === normStr(roomCell));
      if (!room) {
        const existing = currentRooms.find(r => normStr(r.name) === normStr(roomCell));
        room = existing
            ? { id: existing.id, name: existing.name, memberIds: new Array<string> }
            : { id: crypto.randomUUID(), name: roomCell, memberIds:  new Array<string> };
        rooms.push(room);
      }

      for (const cell of cells) {
        if (!cell) continue;
        const matches = groupMembers.filter(m => normStr(m.name) === normStr(cell));
        if (!matches.length) {
          if (!notInGroup.includes(cell)) notInGroup.push(cell);
          continue;
        }
        // Two members can share a name: take the first one not placed yet.
        const member = matches.find(m => !claimed.has(m.name));
        if (!member) {
          if (!duplicateMember.includes(matches[0].name)) duplicateMember.push(matches[0].name);
          continue;
        }
        claimed.add(member.name);
        room.memberIds.push(member.id);
      }
    }

    return { rooms, invalid: notInGroup.length || duplicateMember.length ? { notInGroup, duplicateMember } : null };
  }
  private buildPreviewRows(pasted: readonly Room[], currentRooms: readonly Room[], members: readonly GroupMember[]): RoomRow[] {
    const roomOf = new Map<string, Room>();
    const memberDict : Record<string, string> = Object.fromEntries(members.map(m=> [m.id, m.name]))
    for (const r of currentRooms) for (const memberId of r.memberIds) roomOf.set(memberId, r);
    const existing = new Set(currentRooms.map(r => r.id));

    return pasted.map(room => ({
      Room : {
        id: room.id, name: room.name, status: existing.has(room.id) ? 'exist' : 'new'
      },
      Members: [...room.memberIds].map(id => {
        const from = roomOf.get(id);
        const state = !from ? 'new' : from.id === room.id ? 'stay' : 'move';
        const memberName = memberDict[id];
        return {
          id: id, name: memberName, status: state, icon: STATE_ICON[state]
          , fromRoom: state === 'move' ? from!.name : null };
      }),
    }));
  }


  protected tap(index: number, e: PointerEvent) {

    this.tapCount = index === this.active() ?  Math.min(2, this.tapCount+1) : 1;
    this.active.set(index);
    if (this.tapCount === 2) {
      this.pinned.set(index);
      this.tapCount = 0;
    }


  }
  protected unpin() {
    this.tapCount = 0;
    this.pinned.set(null);
  }
  protected peek(index: number, e: PointerEvent) {
    if (!this.isPinned()) this.active.set(index);
  }
  protected unpeek(index: number) {
    if (!this.pinned())  this.active.set(null)
  }

  protected copyInvalid(header1: string, header2: string) {
    const content = this.invalids();
    if (!content) {
      this.copyState.set(null);
      return;
    }
    const textToCopy = invalidToTsv(content.notInGroup, content.duplicateMember, [header1, header2])
    navigator.clipboard.writeText(textToCopy).then(()=> {
      this.copyState.set('copied')
    }).catch((e)=> {
        console.log(e);
        this.copyState.set('failed');
    });
  }
  protected clearCopy() {
    this.copyState.set(null);
  }

  protected copyState = signal<'copied'| 'failed' | null>(null);
}

interface RoomRow {
  Room: {id: string, name: string, status: 'exist' | 'new'}
  , Members: {
    id: string, name: string, status: 'stay' | 'move' | 'new', icon: string, fromRoom: string | null
  }[],
}

const STATE_ICON = { move: 'swap_horiz', stay: 'check_circle', new: 'person_add' };


export interface PastedRoomsResult {
  rooms: Room[];
  invalid: {notInGroup: string[],  duplicateMember: string[]} | null;
}

const LINE_SPLIT = /\r?\n/;
const CELL_SPLIT =/[,\t]/;

export interface PasteSummary {
  rooms: number;
  created: number;
  people: number;
  move: number;
  stay: number;
  new: number;
}


const cell = (v: string) =>
    /[\t\r\n"]/.test(v) ? `"${v.replace(/"/g, '""')}"` : v;

export function invalidToTsv(
     notInGroup: string[], duplicateMember: string[] ,
    headers: [string, string] = ['Not in group', 'duplicated members'],
): string {
  const groups  = notInGroup;
  const members = duplicateMember;
  const n = Math.max(groups.length, members.length);

  const lines = [headers.map(cell).join('\t')];
  for (let i = 0; i < n; i++) {
    // pad the shorter list with empty cells so both columns stay aligned
    lines.push([groups[i] ?? '', members[i] ?? ''].map(cell).join('\t'));
  }
  return lines.join('\r\n');
}

