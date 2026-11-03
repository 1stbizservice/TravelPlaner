import {
    EGroupDto,
    EGroupMemberDto,
    EUserGroupMemberDto,
    GroupRepo,
    GroupStat
} from "../../../src/app/pages/tour/cldomain/group.repo";
import {Filterable, FilterFrom} from "../../../src/app/utils/types/type-pivoter";
import {AppMemberRole} from "../../../src/app/api/generated-client";
import {Observable, of} from "rxjs";
import {PageDto} from "../../../src/app/pages/tour/cldomain/contracts";

export class FakeGroupRepo extends GroupRepo {
    loadGroupMembers(groupId: string, pageNumber: number, pageSize: number, sorts: string[], filter: FilterFrom<{
        Name: { name: string; type: Filterable.String };
        Role: { name: string; options: { name: string; value: AppMemberRole }[]; type: Filterable.Enum }
    }>): Observable<PageDto<EGroupMemberDto>> {
        return of();
    }

    loadGroups(pageNumber: number, pageSize: number, sorts: string[], filter: FilterFrom<{
        CreatedAtFrom: { name: string; type: Filterable.Date };
        CreatedAtTo: { name: string; type: Filterable.Date };
        Name: { name: string; type: Filterable.String }
    }>): Observable<PageDto<EGroupDto>> {
        return of();
    }

    loadGroupsStat(): Observable<GroupStat> {
        return of();
    }

    loadUserMember(groupId: string): Observable<EUserGroupMemberDto> {
        return of();
    }

}
