
import {AppMemberRole} from "../../../../src/app/api/generated-client";
import {FakeTourWorld} from "./fake-tour-world";
import {SeedMember, SeedRoom} from "./tour-fixture";

const bulkId = (block: number, n: number) =>
    `00000000-0000-4000-9${block.toString(16).padStart(3, '0')}-${n.toString(16).padStart(12, '0')}`;


export interface BulkTripOptions {
    groupId: string;
    tripId: string;
    /** total rooms the trip should have, seed rooms included */
    totalRooms: number;
    /** total members the group should have, seed members included */
    totalMembers: number;
}

export function addBulkTrip(world: FakeTourWorld, o: BulkTripOptions) {
    const data = world.data;

    const seedMemberCount = data.members.filter(m => m.groupId === o.groupId).length;
    const newMembers: SeedMember[] = Array.from({length: Math.max(0, o.totalMembers - seedMemberCount)}, (_, i) => ({
        id: bulkId(1, i + 1),
        groupId: o.groupId,
        name: `Member ${String(i + 1).padStart(3, '0')}`,
        role: i % 10 === 0 ? AppMemberRole.PRIMARY : AppMemberRole.PARTICIPANT,
        userId: 1000 + i,
    }));
    data.members.push(...newMembers);

    const seedRoomCount = data.rooms.filter(r => r.tripId === o.tripId).length;
    const unplaced = newMembers.map(m => m.id);
    const newRooms: SeedRoom[] = Array.from({length: Math.max(0, o.totalRooms - seedRoomCount)}, (_, i) => {
        const capacity = i % 10 === 9 ? 4 : 2;
        const take = [capacity, 1, 0][i % 3];          // full / one member / empty
        return {
            id: bulkId(2, i + 1),
            tripId: o.tripId,
            name: `Room ${String(i + 1).padStart(3, '0')}`,
            capacity,
            memberIds: unplaced.splice(0, take),
        };
    });
    data.rooms.push(...newRooms);

    return {
        memberIds: newMembers.map(m => m.id),
        roomIds: newRooms.map(r => r.id),
        unassignedMemberIds: unplaced,                  // new members that got no room in this trip
    };
}
