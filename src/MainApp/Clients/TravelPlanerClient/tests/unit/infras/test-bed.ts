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
        tick: ()=> TestBed.tick(),


    }
}


export function useCleanBrowserState() {
    beforeEach(()=> {
        localStorage.clear(); sessionStorage.clear();
    })
}

/** Pre-select group/tour the way the browsing pages do (withSaveSelected reads these keys in onInit).
 *  Call AFTER useCleanBrowserState's beforeEach and BEFORE injecting GroupStore/TourStore. */
export function preselect(groupId: string, tourId?: string) {
    localStorage.setItem('selectedgroupId', groupId);
    if (tourId) localStorage.setItem('selectedtourId', tourId);
}
