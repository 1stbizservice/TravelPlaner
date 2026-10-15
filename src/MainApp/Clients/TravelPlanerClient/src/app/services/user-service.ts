import {inject, Service, signal} from "@angular/core";
import {UserClient} from "../api/generated-client";
import {CheckExistService, CheckExistServiceAsync} from "./interfaces/CheckExistService";
import {catchError, filter, map, Observable, of, pipe, switchMap, tap} from "rxjs";
import {patchState, signalStore, withHooks, withMethods, withState} from "@ngrx/signals";
import {rxMethod} from "@ngrx/signals/rxjs-interop";
import {AuthService} from "./auth-service";
import {tapResponse} from "@ngrx/operators";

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

const UserInitState: UserInfo = {displayName: '', email: ''}

export const UserStore = signalStore(
    {providedIn: 'root'},
    withState(UserInitState),
    withMethods((store, userClient = inject(UserClient))=> ({
        load: rxMethod<boolean>(
            pipe(
                filter(v=> v),
                switchMap(_=> userClient.detail()),
                tapResponse({
                    next: (value) => {
                        patchState(store, {displayName: value.displayName, email: value.email})
                        console.log(store.displayName());
                    },
                    error: (_) => {}
                })
            )
        )
    })),
    withHooks({
        onInit: (store, authService = inject(AuthService)) => {
            store.load(authService.IsAuthorized);
        }
    })
)

export type UserInfo = {
    displayName: string,
    email: string,
}
