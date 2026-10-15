import {computed, inject, Service, signal} from "@angular/core";
import {
    AppUserStatus, CreateUserWithPasswordCommand,
    DeviceType,
    ICreateUserWithPasswordCommand,
    ISignInUserPasswordCommand, SignInUserPasswordCommand,
    UserClient
} from "../api/generated-client";
import {catchError, finalize, map, Observable, of, shareReplay, Subscription, switchMap, tap, throwError} from "rxjs";
import {LC_ACCESS_KEY} from "../utils/constants/strings";
import {jwtDecode} from "jwt-decode";
import {email} from "@angular/forms/signals";
import {CookieService} from "ngx-cookie-service";


@Service()
export class AuthService {
    private readonly _userClient = inject(UserClient);
    private readonly _authenState = signal<'idle'| 'running'>('idle');
    private readonly _authorState = signal<'empty'|'pending'|'activated'>('empty');
    public readonly IsAuthorized = computed(()=> this.AuthorState() != 'empty')
    public readonly AuthenState = this._authenState.asReadonly();
    public readonly AuthorState = this._authorState.asReadonly();
    private _refreshed$: Observable<void> | undefined;
    private _authExecuted$: Observable<boolean> | undefined;

    constructor() {
    }

    Logout() {
        this.KickOutUser();
        return this._userClient.logout().pipe(
            tap({
                next: (_) => {
                    this._authenState.set('idle');
                    this._refreshed$ = undefined;
                    this._authExecuted$ = undefined;
                },
                error: (err) => {
                    console.error(err);
                }
            })
        );
    }

    Login(user: {email: string, password: string, remember: boolean} ) {
        this.KickOutUser();
        const payload  = new SignInUserPasswordCommand({
            deviceType: DeviceType.BROWSER, email: user.email, password: user.password, remember: user.remember

        })
        return this._userClient.login(payload)
            .pipe(
                switchMap((_)=> {
                    return this.GetUserStatus();
                }),
                finalize(()=> {
                   this._authenState.set('idle');
                })
            );

    }

    Register(user: {displayName: string, email: string, password: string}) {
        this.KickOutUser();
        const payload  = new  CreateUserWithPasswordCommand({
            displayName: user.displayName, email: user.email, password: user.password
        })
        return this._userClient.register(payload).pipe(
            switchMap((value)=> {
                return this.Login({email: user.email, password: user.password, remember: false});
            }),
            catchError(err => {
                console.log(err);
                return throwError(()=> err);
            })
        );
    }

    Authenticate() {
        console.log('authen');
        if (!this._authExecuted$) {
            this._authenState.set('running');
            this._authExecuted$  = this.RefreshToken().pipe(
                switchMap(()=> {
                    return this.GetUserStatus();
                }),
                finalize(()=>{
                    this._authenState.set('idle');
                    this._authExecuted$ = undefined;
                }),
                catchError(err=>{
                    this.KickOutUser();
                    return of(false);
                }),
                shareReplay(1)
            )
        }
        return this._authExecuted$;
    }
    private readonly loadId = Math.random().toString(36).slice(2, 6);

    RefreshOnce() {
        console.log(`[${this.loadId}] Refresh at ${new Date().toISOString()}`);
        if (!this._refreshed$) {
            console.log(`NO refresh running at ${new Date()}`)

            this._refreshed$ = this.RefreshToken()
                .pipe(
                    finalize(() => {
                        this._refreshed$ = undefined;
                    }),
                    shareReplay(1)
                );

        }
        return this._refreshed$;
    }

    private RefreshToken() {
        return this._userClient.refresh()
            .pipe(
               map((value)=> {
                   return;
               }),
                catchError(err => {
                    console.log(err);
                    return throwError(() => err)
                })
            )
    }
    public GetUserStatus() {
        return this._userClient.detail().pipe(map((value)=> {
            const status = this.GetAuthorStateFromStatus(value.status);
            this._authorState.set(status);
            return true;
        }), catchError(err => {
            return of(false);
        }))
    }



    private GetAuthorStateFromStatus(status: AppUserStatus) {
        switch (status) {
            case 'ACTIVE':
                return 'activated';
            default:
                return 'pending';

        }
    }


    private KickOutUser() {
        this._authenState.set('running');
        this._authorState.set('empty');
    }
}
