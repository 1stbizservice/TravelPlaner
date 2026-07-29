import {Observable} from "rxjs";

export interface CheckExistService {
    isExisted(value: string) : boolean;
}

export interface CheckExistServiceAsync {
    isExisted(value: string) : Observable<boolean>;
}
