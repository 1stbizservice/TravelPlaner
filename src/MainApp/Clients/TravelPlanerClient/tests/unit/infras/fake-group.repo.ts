import {inject} from "@angular/core";
import {Observable, of, throwError} from "rxjs";
import {
    EGroupDto,
    EGroupMemberDto,
    EUserGroupMemberDto,
    GroupFilter,
    GroupMemberFilter,
    GroupRepo,
    GroupStat
} from "../../../src/app/pages/tour/cldomain/group.repo";
import {PageDto} from "../../../src/app/pages/tour/cldomain/contracts";
import {containsIgnoreCase, toPage} from "./fixtures/tour-fixture";
import {FakeTourWorld, sortByTerm} from "./fixtures/fake-tour-world";
import {PAGE_RULES, rejectInvalidPage} from "./api-contracts"

const DAY_MS = 24 * 60 * 60 * 1000;

export class FakeGroupRepo extends GroupRepo {
    private readonly world = inject(FakeTourWorld);

    /** Only groups the current user belongs to, like GET api/Group. */
    loadGroups(pageNumber: number, pageSize: number, sorts: string[], filter: GroupFilter): Observable<PageDto<EGroupDto>> {
        const invalid = rejectInvalidPage(PAGE_RULES.standard, pageNumber, pageSize);
        if (invalid) return invalid;
        const rows = this.myGroups()
            .filter(g => containsIgnoreCase(g.name, filter?.Name))
            .filter(g => !filter?.CreatedAtFrom || g.createdAt >= filter.CreatedAtFrom)
            .filter(g => !filter?.CreatedAtTo || g.createdAt.getTime() < filter.CreatedAtTo.getTime() + DAY_MS);

        const sorted = sortByTerm(rows, sorts, {Name: g => g.name, CreatedAt: g => g.createdAt});
        const page = toPage(sorted, pageNumber, pageSize);
        return of({
            ...page,
            payload: page.payload.map(g => ({
                id: g.id, name: g.name, description: g.description, createdAt: new Date(g.createdAt),
                totalMembers: this.membersOf(g.id).length,
            })),
        });
    }

    loadGroupMembers(groupId: string, pageNumber: number, pageSize: number, sorts: string[], filter: GroupMemberFilter): Observable<PageDto<EGroupMemberDto>> {
        const invalid = rejectInvalidPage(PAGE_RULES.standard, pageNumber, pageSize);
        if (invalid) return invalid;
        const rows = this.membersOf(groupId)
            .filter(m => containsIgnoreCase(m.name, filter?.Name))
            .filter(m => !filter?.Role || m.role === filter.Role);

        const sorted = sortByTerm(rows, sorts, {Name: m => m.name, Role: m => m.role});
        const page = toPage(sorted, pageNumber, pageSize);
        return of({...page, payload: page.payload.map(m => ({id: m.id, groupId: m.groupId, name: m.name, role: m.role}))});
    }

    loadGroupsStat(): Observable<GroupStat> {
        const groups = this.myGroups();
        return of({
            groupsCount: groups.length,
            membersCount: groups.reduce((sum, g) => sum + this.membersOf(g.id).length, 0),
            latestCreation: new Date(Math.max(...groups.map(g => g.createdAt.getTime()))),
        } as GroupStat);
    }

    /** The current user's own member row in that group; 404-like error when not a member (GSMiddleware). */
    loadUserMember(groupId: string): Observable<EUserGroupMemberDto> {
        const me = this.membersOf(groupId).find(m => m.isMe);
        const group = this.world.data.groups.find(g => g.id === groupId);
        if (!me || !group) return throwError(() => ({status: 404, message: 'groupId is invalid'}));
        return of({id: me.id, groupId, name: me.name, role: me.role, isOwner: group.ownerIsMe});
    }

    private membersOf(groupId: string) {
        return this.world.data.members.filter(m => m.groupId === groupId);
    }
    private myGroups() {
        return this.world.data.groups.filter(g => this.membersOf(g.id).some(m => m.isMe));
    }
}
