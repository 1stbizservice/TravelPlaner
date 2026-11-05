import {AppMemberRole, TourStatus} from "../../../../src/app/api/generated-client";
import {PageDto} from "../../../../src/app/pages/tour/cldomain/contracts";

/**
 * Static seed data shared by the fake repos.
 *
 * Shape of the world (current user = "Minh"):
 *   G1 "Da Nang team building" — Minh is OWNER (PRIMARY), 7 members (1 PRIMARY co-lead, 1 member with no account)
 *      T1 "Da Nang 3D2N"   Planning — 3 trips:
 *         TRIP_A  Ba Na Hills  — 4 rooms: full (2/2), partial (1/2), empty, big (3/4)
 *         TRIP_B  Hoi An       — 2 rooms (M1 is in a room here AND in TRIP_A: allowed, different trips)
 *         TRIP_C  My Son       — no rooms
 *      T2 "Hue day trip"   OnGoing  — 1 trip, 1 room   (a 2nd tour in the same group: draft-isolation tests, TP-40)
 *      T3 "Sapa 2025"      Archived — no trips
 *   G2 "Family"            — Minh is PRIMARY but not owner, 3 members
 *      T4 "Phu Quoc"       Planning — 1 trip, 2 rooms
 *   G3 "Book club"         — Minh is PARTICIPANT, 2 members, no tours
 *
 * Ids are uuid-shaped like real ones (crypto.randomUUID / Postgres uuid).
 */
const uid = (n: number) => `00000000-0000-4000-8000-${n.toString(16).padStart(12, '0')}`;

export const IDS = {
    G1: uid(0x101), G2: uid(0x102), G3: uid(0x103),

    // G1 members
    MINH_G1: uid(0x201), M1: uid(0x202), M2: uid(0x203), M3: uid(0x204), M4: uid(0x205), M5: uid(0x206), NO_ACCOUNT: uid(0x207),
    // G2 members
    MINH_G2: uid(0x211), OWNER_G2: uid(0x212), G2_P1: uid(0x213),
    // G3 members
    MINH_G3: uid(0x221), OWNER_G3: uid(0x222),

    T1: uid(0x301), T2: uid(0x302), T3: uid(0x303), T4: uid(0x304),

    TRIP_A: uid(0x401), TRIP_B: uid(0x402), TRIP_C: uid(0x403), TRIP_T2: uid(0x404), TRIP_T4: uid(0x405),

    // TRIP_A rooms
    ROOM_A1_FULL: uid(0x501), ROOM_A2_PARTIAL: uid(0x502), ROOM_A3_EMPTY: uid(0x503), ROOM_A4_BIG: uid(0x504),
    // TRIP_B rooms
    ROOM_B1: uid(0x511), ROOM_B2: uid(0x512),
    // other tours
    ROOM_T2_1: uid(0x521), ROOM_T4_1: uid(0x531), ROOM_T4_2: uid(0x532),
} as const;

const d = (iso: string) => new Date(iso);

export interface SeedGroup { id: string; name: string; description: string; createdAt: Date; ownerIsMe: boolean }
export interface SeedMember { id: string; groupId: string; name: string; role: AppMemberRole; userId?: number; isMe?: boolean }
export interface SeedTour { id: string; groupId: string; name: string; status: TourStatus; createdAt: Date }
export interface SeedTrip { id: string; tourId: string; location: string; dateFrom: Date; dateTo: Date }
export interface SeedRoom { id: string; tripId: string; name: string; capacity: number; memberIds: string[] }

export interface TourWorld {
    groups: SeedGroup[];
    members: SeedMember[];
    tours: SeedTour[];
    trips: SeedTrip[];
    rooms: SeedRoom[];
}

/** A fresh, independent copy every call — tests can mutate it freely. */
export function seedWorld(): TourWorld {

    const data =  {
        groups: [
            {id: IDS.G1, name: 'Da Nang team building', description: 'Company trip 2026', createdAt: d('2026-09-01T02:00:00Z'), ownerIsMe: true},
            {id: IDS.G2, name: 'Family', description: '', createdAt: d('2026-09-15T02:00:00Z'), ownerIsMe: false},
            {id: IDS.G3, name: 'Book club', description: 'Weekend readers', createdAt: d('2026-10-01T02:00:00Z'), ownerIsMe: false},
        ],
        members: [
            {id: IDS.MINH_G1, groupId: IDS.G1, name: 'Minh', role: AppMemberRole.PRIMARY, userId: 1, isMe: true},
            {id: IDS.M1, groupId: IDS.G1, name: 'An', role: AppMemberRole.PRIMARY, userId: 2},
            {id: IDS.M2, groupId: IDS.G1, name: 'Bình', role: AppMemberRole.PARTICIPANT, userId: 3},
            {id: IDS.M3, groupId: IDS.G1, name: 'Chi', role: AppMemberRole.PARTICIPANT, userId: 4},
            {id: IDS.M4, groupId: IDS.G1, name: 'Dũng', role: AppMemberRole.PARTICIPANT, userId: 5},
            {id: IDS.M5, groupId: IDS.G1, name: 'Em', role: AppMemberRole.PARTICIPANT, userId: 6},
            {id: IDS.NO_ACCOUNT, groupId: IDS.G1, name: 'Guest (no account)', role: AppMemberRole.PARTICIPANT},

            {id: IDS.MINH_G2, groupId: IDS.G2, name: 'Minh', role: AppMemberRole.PRIMARY, userId: 1, isMe: true},
            {id: IDS.OWNER_G2, groupId: IDS.G2, name: 'Mom', role: AppMemberRole.PRIMARY, userId: 7},
            {id: IDS.G2_P1, groupId: IDS.G2, name: 'Little sister', role: AppMemberRole.PARTICIPANT, userId: 8},

            {id: IDS.MINH_G3, groupId: IDS.G3, name: 'Minh', role: AppMemberRole.PARTICIPANT, userId: 1, isMe: true},
            {id: IDS.OWNER_G3, groupId: IDS.G3, name: 'Hà', role: AppMemberRole.PRIMARY, userId: 9},
        ],
        tours: [
            {id: IDS.T1, groupId: IDS.G1, name: 'Da Nang 3D2N', status: TourStatus.Planning, createdAt: d('2026-09-02T03:00:00Z')},
            {id: IDS.T2, groupId: IDS.G1, name: 'Hue day trip', status: TourStatus.OnGoing, createdAt: d('2026-09-20T03:00:00Z')},
            {id: IDS.T3, groupId: IDS.G1, name: 'Sapa 2025', status: TourStatus.Archived, createdAt: d('2025-12-01T03:00:00Z')},
            {id: IDS.T4, groupId: IDS.G2, name: 'Phu Quoc', status: TourStatus.Planning, createdAt: d('2026-10-05T03:00:00Z')},
        ],
        trips: [
            {id: IDS.TRIP_A, tourId: IDS.T1, location: 'Ba Na Hills', dateFrom: d('2026-12-01T00:00:00Z'), dateTo: d('2026-12-02T00:00:00Z')},
            {id: IDS.TRIP_B, tourId: IDS.T1, location: 'Hoi An', dateFrom: d('2026-12-02T00:00:00Z'), dateTo: d('2026-12-03T00:00:00Z')},
            {id: IDS.TRIP_C, tourId: IDS.T1, location: 'My Son', dateFrom: d('2026-12-03T00:00:00Z'), dateTo: d('2026-12-03T00:00:00Z')},
            {id: IDS.TRIP_T2, tourId: IDS.T2, location: 'Hue citadel', dateFrom: d('2026-11-01T00:00:00Z'), dateTo: d('2026-11-01T00:00:00Z')},
            {id: IDS.TRIP_T4, tourId: IDS.T4, location: 'Phu Quoc', dateFrom: d('2027-01-10T00:00:00Z'), dateTo: d('2027-01-14T00:00:00Z')},
        ],
        rooms: [
            {id: IDS.ROOM_A1_FULL, tripId: IDS.TRIP_A, name: 'A1', capacity: 2, memberIds: [IDS.MINH_G1, IDS.M1]},
            {id: IDS.ROOM_A2_PARTIAL, tripId: IDS.TRIP_A, name: 'A2', capacity: 2, memberIds: [IDS.M2]},
            {id: IDS.ROOM_A3_EMPTY, tripId: IDS.TRIP_A, name: 'A3', capacity: 2, memberIds: []},
            {id: IDS.ROOM_A4_BIG, tripId: IDS.TRIP_A, name: 'A4 family', capacity: 4, memberIds: [IDS.M3, IDS.M4, IDS.NO_ACCOUNT]},
            // M5 is unassigned in TRIP_A

            {id: IDS.ROOM_B1, tripId: IDS.TRIP_B, name: 'B1', capacity: 2, memberIds: [IDS.M1, IDS.M5]},
            {id: IDS.ROOM_B2, tripId: IDS.TRIP_B, name: 'B2', capacity: 2, memberIds: [IDS.M2]},

            {id: IDS.ROOM_T2_1, tripId: IDS.TRIP_T2, name: 'Bus seat 1', capacity: 2, memberIds: [IDS.MINH_G1]},

            {id: IDS.ROOM_T4_1, tripId: IDS.TRIP_T4, name: 'Villa 1', capacity: 4, memberIds: [IDS.MINH_G2, IDS.OWNER_G2]},
            {id: IDS.ROOM_T4_2, tripId: IDS.TRIP_T4, name: 'Villa 2', capacity: 4, memberIds: [IDS.G2_P1]},
        ],
    };

    return  data;
}

/** Same paging contract as the API: 1-based pageNumber, total = all matches. */
export function toPage<T>(all: T[], pageNumber: number, pageSize: number): PageDto<T> {
    const start = (pageNumber - 1) * pageSize;
    return {pageNumber, pageSize, total: all.length, payload: all.slice(start, start + pageSize)};
}

export const containsIgnoreCase = (value: string, term?: string | null) =>
    !term || value.toLowerCase().includes(term.toLowerCase());
