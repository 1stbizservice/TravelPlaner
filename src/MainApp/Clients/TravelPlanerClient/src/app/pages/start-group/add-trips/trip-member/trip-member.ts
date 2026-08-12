import {Component, forwardRef, inject, signal} from "@angular/core";
import {SingleFormGroupComponent} from "../../../../services/interfaces/SingleFormGroupComponent";
import {
  FormBuilder,
  FormControl,
  FormGroup,
  NG_VALIDATORS,
  NG_VALUE_ACCESSOR,
  ReactiveFormsModule
} from "@angular/forms";
import {MatButton, MatIconButton} from "@angular/material/button";
import {
  MatExpansionPanel,
  MatExpansionPanelDescription,
  MatExpansionPanelHeader,
  MatExpansionPanelTitle
} from "@angular/material/expansion";
import {MatIcon} from "@angular/material/icon";
import {MatListOption, MatSelectionList} from "@angular/material/list";
import {MatFormField, MatInput} from "@angular/material/input";
import {MatBadge} from "@angular/material/badge";
import {TripMemberSelection} from "../trip-member-selection/trip-member-selection";

@Component({
  selector: "app-trip-member",
  imports: [
    ReactiveFormsModule,
    MatButton,
    MatExpansionPanel,
    MatExpansionPanelDescription,
    MatExpansionPanelHeader,
    MatExpansionPanelTitle,
    MatIcon,
    MatIconButton,
    MatListOption,
    MatSelectionList,
    MatInput,
    MatFormField,
    MatBadge,
    TripMemberSelection
  ],
  templateUrl: "./trip-member.html",
  styleUrl: "./trip-member.scss",
  providers:[
    {provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => TripMember), multi: true},
    {provide: NG_VALIDATORS, useExisting:forwardRef(() => TripMember), multi: true,}
  ]
})
export class TripMember extends SingleFormGroupComponent {
    private readonly fb = inject(FormBuilder);
    protected override MainFG = this.fb.group({
      name: new FormControl<string>(''),
      members: new FormControl<string[]>([]),
    })
  
  public CurrentMember = signal<string[]>(this.MainFG.controls.members.getRawValue() ?? [])
  
  constructor() {
    super("TripMember");

  }

  protected selectAllIntoRoom() {

  }

  protected select($event: any) {
    
  }

  protected openPopover($index: any) {
    
  }

  protected readonly console = console;
}
