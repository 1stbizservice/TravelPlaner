import {afterNextRender, Component, inject} from "@angular/core";
import {MatFormField, MatInput, MatLabel} from "@angular/material/input";
import {UserService} from "../../services/user-service";

@Component({
  selector: "clapp-manage-trips",
  imports: [
    MatFormField,
    MatLabel,
    MatInput
  ],
  templateUrl: "./manage-trips.html",
  styleUrl: "./manage-trips.scss",
})
export class ManageTrips {
  private readonly _userService = inject(UserService);
  public readonly userInfo = this._userService.UserInfo;
  constructor() {
    this._userService.loadUser().subscribe();
  }

  protected refreshData() {
    this._userService.loadUser().subscribe();
  }
}
