import {Service, signal} from "@angular/core";


@Service()
export class ProgressService {
    private _timer? : ReturnType<typeof setTimeout>;
    private _inFlight = 0;
    private readonly _state = signal<'init' | 'running' | 'error' | 'success'>('init');
    public readonly State = this._state.asReadonly();

    public start() {
        clearTimeout(this._timer);
        this._inFlight++;
        this._state.set('running');
    }
    public stop(error:boolean) {
        this._inFlight = Math.max(0, this._inFlight-1);
        if (error && this._inFlight == 0) {
            this._state.set('error');
            this.scheduleHide(2000);
        }
        if (!error && this._inFlight ==0) {
            this._state.set('success');
            this.scheduleHide(200);
        }
    }
    private scheduleHide(ms: number) {
        clearTimeout(this._timer);
        this._timer = setTimeout(() => {
            if (this._inFlight === 0) this._state.set('init');
        }, ms)
    }
}
