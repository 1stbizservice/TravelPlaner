import {inject, Service, signal} from "@angular/core";
import {UserClient} from "../api/generated-client";
import {CheckExistService, CheckExistServiceAsync} from "./interfaces/CheckExistService";
import {catchError, map, Observable, of, tap} from "rxjs";

@Service()
export class UserService implements CheckExistServiceAsync {
    private readonly _userClient = inject(UserClient)
    private readonly _userInfo = signal<UserInfo>({displayName: '', email: ''});
    public readonly UserInfo = this._userInfo.asReadonly();

    isExisted(value: string): Observable<boolean> {
        const result = this._userClient.name(value);
        return result.pipe(
            map(x=> false),
            catchError((err, caught) => {
                return of(true);
            })
        );
    };

    loadUser() {
        return this._userClient.info().pipe(tap((value)=> {
            this._userInfo.set(value as UserInfo);
        }))
    }

}

export type UserInfo = {
    displayName: string,
    email: string,
}
