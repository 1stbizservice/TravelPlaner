import {EnvironmentProviders, Provider, ProviderToken} from "@angular/core";
import {TestBed} from "@angular/core/testing";
import {beforeEach} from "vitest";

type Providers = (Provider | EnvironmentProviders)[];

export function setupTestBed(providers: Providers) {
    TestBed.configureTestingModule({providers});
    return {
        get: <T>(token: ProviderToken<T>) => TestBed.inject(token),
        restart() {
            TestBed.resetTestingModule();
            TestBed.configureTestingModule({ providers });
        },
    }
}


export function useCleanBrowserState() {
    beforeEach(()=> {
        localStorage.clear(); sessionStorage.clear();
    })
}

