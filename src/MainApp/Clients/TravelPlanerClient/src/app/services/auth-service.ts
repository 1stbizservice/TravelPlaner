import {inject, Service, signal} from "@angular/core";
import {RefreshTokenPayload, TokenResult, UserClient} from "../api/generated-client";
import {finalize, map, Subscription} from "rxjs";
import {LC_ACCESS_KEY, LC_REFRESH_KEY} from "../utils/constants/strings";
import {jwtDecode} from "jwt-decode";
import {email} from "@angular/forms/signals";

@Service()
export class AuthService {
    private readonly _userClient = inject(UserClient);
    private readonly _authenState = signal<'idle'| 'running'| 'complete'>('idle');
    private readonly _authorState = signal<'empty'|'pending'|'activated'>('pending');
    public readonly AuthenState = this._authenState.asReadonly();
    public readonly AuthorState = this._authorState.asReadonly();
    private _token= "";
    public get Token() {return this._token;}

    Logout() {
        const token = this.getStoredToken();
        this.KickOutUser();
        let sub: Subscription = new Subscription();

        if (token?.jwt.sid || token?.refresh) {
            sub = this._userClient.logout({deviceId: token.jwt.sid, token: token.refresh}).subscribe({
                next: (_) => {
                    console.log('logged out');
                },
                error: (err) => {
                    console.error(err);
                }
            })
        }
        this.clearStoredToken();
        this._authenState.set('complete');
        return sub;

    }

    Login(user: {email: string, password: string}) {
        this.KickOutUser();
        return this._userClient.login({email: user.email, password: user.password})
            .pipe(
                finalize(() => {
                    this._authenState.set('complete');
                }),
                map((value)=> {
                    return this.mapTokenResult(value);
                })
            )
            .subscribe({
                next: (value)=> {
                    this.setAuthenticatedUser(value.access, value.refresh, value.token.status);
                },
                error: (error) => {
                    this._authorState.set('empty');
                }
            })

    }

    Register(user: {displayName: string, email: string, password: string}) {
        this.KickOutUser();
        return this._userClient.register({
            userDisplayName: user.displayName, email: user.email, password: user.password
        }).pipe(finalize(() => {
            this._authenState.set('complete');
        })).subscribe({
            next: (value) => {
                this._authorState.set(value.activated ? 'activated' : 'pending');
                this.Login({email: user.email, password: user.password});
            },
            error: (error) => {
                console.log(error);
            }
        })
    }

    Authenticate() {
        this._authenState.set('running');

        const token = this.getStoredToken();
        let sub: Subscription = new Subscription();
        if (!token) {
            this._authorState.set('empty');
            this._authenState.set('complete');
            return sub;
        }

        const payload : RefreshTokenPayload = {
            token: token?.refresh!,
            deviceId: token?.jwt.sid!
        }
        sub = this._userClient.refresh(payload).
        pipe(
            finalize(() => {
                this._authenState.set('complete');
            }),
            map((value)=> {
                return this.mapTokenResult(value);
            })
        ).subscribe({
            next: (value) => {
                this.setAuthenticatedUser(value.access, value.refresh, value.token.status);
            },
            error: (err) => {
                this.clearStoredToken();
                console.log(err);
            },
        })
        return sub;
    }
    private GetAuthorStateFromStatus(status: string) {
        switch (status) {
            case 'ACTIVATE':
                return 'activated';
            default:
                return 'pending';

        }
    }
    private mapTokenResult(result: TokenResult) {
        const token = this.getAccessToken(result.accessToken);
        if (!token) throw 'Invalid token';
        return {access: result.accessToken, refresh: result.refreshToken, token: token}
    }

    private setAuthenticatedUser(access: string, refresh: string, status: string) {
        this.setStoredToken({access:access, refresh: refresh});
        //add token to header.
        this._token = access;
        this._authorState.set(this.GetAuthorStateFromStatus(status));
    }

    private KickOutUser() {
        this.clearStoredToken();
        this._authenState.set('running');
        this._authorState.set('empty');
    }
    private getAccessToken(token: string) {

        try {
            return  jwtDecode<AccessToken>(token);
        } catch (e) {
            console.log(e);
            return  null;
        }
    }

    private getStoredToken()  {

        const access = localStorage.getItem(LC_ACCESS_KEY);
        const refresh = localStorage.getItem(LC_REFRESH_KEY);

        if (!access || !refresh)  return null;
        const jwt = this.getAccessToken(access);
        return jwt ? {jwt: jwt, access: access, refresh: refresh} : null;
    }
    private setStoredToken(token: {access: string, refresh: string}) {
        localStorage.setItem(LC_ACCESS_KEY, token.access);
        localStorage.setItem(LC_REFRESH_KEY, token.refresh);
    }
    private clearStoredToken() {
        localStorage.removeItem(LC_ACCESS_KEY);
        localStorage.removeItem(LC_REFRESH_KEY);
    }
}

type AccessToken = {
    aud: string,
    iss: string,
    exp: number,
    sub: string,
    email: string,
    name: string,
    jti: string,
    sid: string,
    Role: string,
    iat: number,
    nbf: number,
    status: string,
}
