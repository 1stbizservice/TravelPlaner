import {computed, inject, Service, signal} from "@angular/core";
import {AuthService} from "./auth-service";
import moment from "moment/moment";
import {FormControl} from "@angular/forms";
import {Moment} from "moment";
import {tap, timer} from "rxjs";

@Service()
export class TripsService {
    private readonly _authService = inject(AuthService);
    private readonly isLoggedIn = computed(()=> {
        return this._authService.AuthorState() == 'activated';
    })

    public get NewId() :string {return crypto.randomUUID();}

    private readonly _savedTrips = signal<TripData[]>([]);
    private readonly _trips = signal<TripData[]>([]);
    public  readonly Trips = this._trips.asReadonly();

    private readonly _savedMembers = signal<MemberData[]>([]);
    private readonly _members = signal<MemberData[]>([]);
    public  readonly Members = this._members.asReadonly();

    public readonly RoomAllocations = computed(()=>{
        const trips = this.Trips();
        const alloc = new Set<MemberAllocTripRoom>();
        trips.forEach((t)=> {
            t.roomsBreakDown.forEach(r=>{
                r.members.forEach(m=>{
                    alloc.add({tripId: t.id, room: {id: r.id, name: r.name}, member: {id: m.id, name: m.name}});
                    // trip, room, member
                    // 1    r1     m1
                    // 1    r2     m2, m3
                    // 1    r3     m4
                    //-------------------
                    // 2    r21     m1, m5
                    // 2    r22     m2,m3
                })
            })
        });
        return alloc;
    })

    public GetRoomAllocation(tripId: string) {
        return [...this.RoomAllocations()].filter(r=>r.tripId == tripId);
    }
    public GetTripId(roomId: string) {
        return this.Trips().find(t => t.roomsBreakDown.some(r=>r.id==roomId))?.id ?? '';
    }

    public Load() {
        //mockup
        return  timer(500).pipe(tap(_=>{
            const mockup: TripData[] = [
                {id: this.NewId, location: "loc1", dateFrom: moment(new Date(2026, 7, 11))  ,  dateTo: moment(new Date(2026, 7, 13))
                    , roomsBreakDown: [
                        {id: this.NewId, name: "loc1room1"
                            , members: [
                                {id: this.NewId ,name: "m11"},
                                {id: this.NewId ,name: "m12"},
                            ]
                        },
                        {id: this.NewId, name: "loc1room2"
                            , members: [
                                {id: this.NewId ,name: "m21"},
                            ]
                        },
                        {id: this.NewId, name: "loc1room3"
                            , members: [
                                {id: this.NewId ,name: "m22"},
                            ]
                        },
                    ]
                },
                {id: this.NewId, location: "loc2", dateFrom: moment(new Date(2026, 7, 14)),  dateTo: moment(new Date(2026, 7, 17))
                    , roomsBreakDown: [
                        {id: this.NewId, name: "loc2room1"
                            , members: [
                                {id: this.NewId ,name: "m22"},
                                {id: this.NewId ,name: "m12"},
                            ]
                        },
                        {id: this.NewId, name: "loc2room2"
                            , members: [
                                {id: this.NewId ,name: "m11"},
                                {id: this.NewId ,name: "m21"},
                            ]
                        },
                    ]
                }
            ];
            this._trips.set(mockup);
            this._savedTrips.set(mockup);
            const members = new Set<MemberData>();
            mockup.forEach(t=>{
                t.roomsBreakDown.forEach(r=> {
                    r.members.forEach(m=> members.add(m))
                })
            })
            this._members.set([...members]);
            this._savedMembers.set([...members]);

        }));
    }

    public Restore() {
        this._trips.set(this._savedTrips());
        this._members.set(this._savedMembers());
    }

    public Save(values: TripData[]) {
        //this._trips.set(values);
    }
}

export type MemberAllocTripRoom = {tripId: string, room: RoomData, member: MemberData}
export type RoomData  = {
    id: string,
    name: string,
}

export type TripData = {
    id: string,
    location: string,
    dateFrom: Moment | null,
    dateTo: Moment | null,
    roomsBreakDown : RoomBreakDown[]
}
export type RoomBreakDown = {
    id: string,
    name: string,
    members: MemberData[]
}
export type MemberData = {
    id: string,
    name: string,
}
