import {inject, Service} from "@angular/core";
import {UserClient} from "../api/generated-client";
import {CheckExistService, CheckExistServiceAsync} from "./interfaces/CheckExistService";
import {catchError, map, Observable, of} from "rxjs";

@Service()
export class UserService implements CheckExistServiceAsync {
    private readonly userClient = inject(UserClient)
    isExisted(value: string): Observable<boolean> {
        const result = this.userClient.name(value);
        return result.pipe(
            map(x=> x.valid),
            catchError((err, caught) => {
                console.log(err);
                return of(true);
            })
        );
    }

}
