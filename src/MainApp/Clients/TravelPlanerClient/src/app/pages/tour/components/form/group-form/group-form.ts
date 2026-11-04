import {
  afterNextRender,
  Component,
  computed,
  effect,
  ElementRef,
  inject,
  Injector,
  signal,
  ViewChild
} from "@angular/core";
import {DialogRef} from "@angular/cdk/dialog";
import {FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators} from "@angular/forms";
import { GroupMemberStore} from "../../../clapp/group-member.store";
import {GroupStore} from "../../../clapp/group.store";
import {Group} from "../../../cldomain/group.model";
import {TranslocoDirective} from "@jsverse/transloco";
import {JsonPipe, NgTemplateOutlet} from "@angular/common";
import {PageSizes} from "../../../../../utils/constants/numbers";
import {parsePastedMembers, ParsePastedMembersResult} from "../../../cldomain/tour.service";
import {AppMemberRole} from "../../../../../api/generated-client";
import {PageEvent, Paginator} from "../../layouts/paginator/paginator";
import {buildNames, NameTemplate, parseNameTemplate} from "../../../../../utils/helpers/strings";
import {App} from "../../../../../app";
import {CalculatePreviousPage} from "../../../../../utils/helpers/pages";
import {GroupMemberDraftStore, TablePageSize} from "../../../clapp/group.form.store";


const defaultPasteSummary = {added:0, headerSkipped: false, duplicates: 0};

@Component({
  selector: "app-group-form",
  imports: [
    ReactiveFormsModule,
    TranslocoDirective,
    Paginator,

    FormsModule,
  ],
  providers: [GroupMemberStore, GroupMemberDraftStore],
  templateUrl: "./group-form.html",

  styleUrl: "./group-form.css",
})
export class GroupForm {
  protected isValid = computed(()=>{
    return this.form.valid && this.memberDraftStore.valid();
  })
  private readonly dialogRef = inject(DialogRef);
  protected readonly memberDraftStore = inject(GroupMemberDraftStore);

  protected readonly form = new FormGroup({
    name: new FormControl('', {validators: [Validators.required]}),
    description: new FormControl('')
  })

  protected readonly roleSelect = new FormControl<AppMemberRole>(AppMemberRole.PARTICIPANT, {nonNullable: true})


  protected readonly selectedCount =
      computed(()=> this.memberDraftStore.selectedRoomIds().size);




  protected pasteSummary = signal<ParsePastedMembersResult>(defaultPasteSummary)
  protected pastedMembers  = new Set<{name: string, role: AppMemberRole}>();
  protected closeDialog() {
    this.dialogRef?.close()
  }

  constructor() {
    effect(() => {
      const groupName = this.memberDraftStore.name();
      const groupDescription = this.memberDraftStore.description();
      this.form.setValue({name: groupName, description: groupDescription}, {emitEvent: false})
    });
  }


  protected addOne() {
    const addedId = this.memberDraftStore.addMember({name: '', groupRole: AppMemberRole.PARTICIPANT});
    this.focusRow(addedId);
  }

  protected togglePanel(type: 'many'| 'paste'| 'none') {
    if (this.panel() === type) this.panel.set('none');
    else this.panel.set(type);
  }
  protected panel = signal<'many'| 'paste'| 'none'>('none')
  protected readonly PageSizes = PageSizes;

  protected addMany(addNumber: number, pattern: string) {
    const start = this.memberDraftStore.totalRecords() + 1
    const template : NameTemplate  =
        parseNameTemplate(pattern, start) ?? {prefix: pattern + '', pad: 0, suffix: '', start: start}
    console.log(template);
    const memberNames = buildNames(template, addNumber);
    let addedId = memberNames.map(m=>
      this.memberDraftStore.addMember({name: m, groupRole: AppMemberRole.PARTICIPANT})
    )[0]
    this.focusRow(addedId);
  }

  protected addPasted() {
    let addedId = '';
    this.pastedMembers.forEach(member => {
      addedId = this.memberDraftStore.addMember({name: member.name, groupRole: member.role})
    })
    this.pastedMembers.clear();
    this.pasteSummary.set(defaultPasteSummary);
    this.focusRow(addedId);

  }

  protected parseText(value: string) {
    const defaultRole = this.roleSelect.getRawValue();
    const parseResult = parsePastedMembers(value, {defaultRole: defaultRole, skipHeader: true}, (member)=> {
      this.pastedMembers.add({name: member.name, role: member.role})
    });
    this.pasteSummary.set(parseResult);

  }

  protected readonly AppMemberRole = AppMemberRole;

  protected setRole4Selected() {
    this.memberDraftStore.selectedRoomIds()
        .forEach(id => this.memberDraftStore.updateMember({id: id, groupRole: this.roleSelect.getRawValue()}));
    this.clear4Selected();
  }

  protected delete4Selected() {
    this.memberDraftStore.selectedRoomIds()
        .forEach(id => this.memberDraftStore.deleteMember(id));
    this.clear4Selected();
    const currentPage = this.memberDraftStore.filter().pageNumber;
    this.memberDraftStore.toPage(Math.max(currentPage-1, 1));
  }

  protected clear4Selected() {
    this.memberDraftStore.clearSelection();
  }

  protected toggleAllOnPage() {
    this.memberDraftStore.togglePage()
  }

  protected setQuery(value: string) {
    this.memberDraftStore.setFilterName(value);
  }

  protected toggleRow(id: string, selected: boolean) {
    this.memberDraftStore.toggleRow(id);
  }

  protected renameMember(id: string, value: string) {
    console.log('rename')
    this.memberDraftStore.updateMember({id: id,name: value});
  }

  protected setRole(id: string, value: AppMemberRole) {
    this.memberDraftStore.updateMember({id: id, groupRole: value})
  }

  protected removeMember(id: string) {
    this.memberDraftStore.deleteMember(id)
  }

  protected rangeLabel = computed(()=> {

    return ''
  })

  protected goToPage(page: PageEvent) {
    this.memberDraftStore.toPage(page.pageIndex+1);
  }

  protected summaryLabel() {
    return "";
  }

  protected save() {

  }

  protected readonly open = open;


  @ViewChild('body') body!: ElementRef<HTMLDivElement>;
  @ViewChild('members') members!: ElementRef<HTMLElement>;
  @ViewChild('gridBody') gridBody!: ElementRef<HTMLElement>;


  private injector = inject(Injector);
  protected revealMembers($event?: PointerEvent) {
    if (($event?.target as HTMLElement)?.closest('select')) return;
    const b = this.body.nativeElement;
    const s = this.members.nativeElement;
    const top = b.scrollTop + s.getBoundingClientRect().bottom - b.getBoundingClientRect().bottom;
    if (Math.abs(b.scrollTop - top) < 2) return;
    const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
    b.scrollTo({ top, behavior: reduce ? 'auto' : 'smooth' });

  }

  protected justAddedId = signal('');

  private focusRow(id: string) {
    this.setQuery('');
    const index = this.memberDraftStore.mergedEntities().findIndex(r => r.id === id);
    console.log(index);
    console.log(Math.floor(index / TablePageSize));
    const pageTo = Math.max(Math.floor(index / TablePageSize) + 1, 1);
    this.memberDraftStore.toPage(pageTo);
    this.justAddedId.set(id);
    afterNextRender(() => {
      this.gridBody.nativeElement
          .querySelector<HTMLInputElement>(`[data-row-id="${id}"] .tp-cg-name`)
          ?.focus();
    }, { injector: this.injector });
  }
}

