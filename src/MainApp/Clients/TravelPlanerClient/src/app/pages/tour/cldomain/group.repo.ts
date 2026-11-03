import {inject, Injectable, Service} from "@angular/core";
import {Group, GroupMember, GroupRole} from "./group.model";
import {
    AppMemberRole,
    GroupClient,
    GroupDto,
    GroupMemberDto,
    GroupStatDto, IGroupStatDto,
    UserGroupMemberDto
} from "../../../api/generated-client";
import {EntityConvert, PageDto} from "./contracts";
import {catchError, Observable, of} from "rxjs";
import {Filterable, FilterFrom, FilterField, FilterableFieldDef} from "../../../utils/types/type-pivoter";
import {App} from "../../../app";

export interface EGroupDto {
    id: string;
    name: string;
    description: string;
    totalMembers: number;
    createdAt: Date;
}
export interface EGroupMemberDto {
    id: string;
    groupId: string;
    name: string;
    role: AppMemberRole;
}
export interface EUserGroupMemberDto {
    id: string;
    groupId: string;
    name: string;
    role: AppMemberRole;
    isOwner: boolean;
}
export interface GroupStat extends IGroupStatDto {}

export const GroupFilterFields = {
    Name:          { type: Filterable.String, name: 'filterByName' },
    CreatedAtFrom: { type: Filterable.Date,   name: 'filterByDateFrom' },
    CreatedAtTo:   { type: Filterable.Date,   name: 'filterByDateTo' },
} satisfies Record<string, FilterableFieldDef>;

export type GroupFilter = FilterFrom<typeof GroupFilterFields>

export enum GroupSort {CreatedAtAsc='CreatedAt', CreatedAtDesc = '-CreatedAt',  Name='Name'}

export const GroupMemberFilterFields = {
    Name:            { type: Filterable.String, name: 'filterByName' },
    Role: {type: Filterable.Enum, name: 'filterByGroupRole', options: [
            {name: 'groupRolePRIMARY', value:  AppMemberRole.PRIMARY},
            {name: 'groupRolePARTICIPANT', value: AppMemberRole.PARTICIPANT}
    ]}
} satisfies Record<string, FilterableFieldDef>;
export type GroupMemberFilter = FilterFrom<typeof GroupMemberFilterFields>
export enum GroupMemberSort { Name='Name', Role='Role'}

export abstract class GroupRepo {
    abstract loadGroups(pageNumber: number, pageSize: number, sorts: string[], filter: GroupFilter) : Observable<PageDto<EGroupDto>>;
    abstract loadGroupMembers(groupId: string, pageNumber: number, pageSize: number, sorts: string[], filter: GroupMemberFilter) : Observable<PageDto<EGroupMemberDto>>;
    abstract loadGroupsStat() : Observable<GroupStat>;
    abstract loadUserMember(groupId: string) : Observable<EUserGroupMemberDto>;
    groupEntityConverter : EntityConvert<Group, EGroupDto> = (pl: EGroupDto) => ({id: pl.id, name: pl.name, description: pl.description, totalMembers: pl.totalMembers, createdAt: pl.createdAt})
    groupMemberEntityConverter : EntityConvert<GroupMember, EGroupMemberDto> = (pl: EGroupMemberDto) => ({id: pl.id, name: pl.name, groupId: pl.groupId, groupRole: pl.role})

    extractPermission(actor: EUserGroupMemberDto, member: GroupMember) :MemberPermission  {
        if (actor.id === member.id) return readOnlyPerm;
        if (actor.isOwner) return  fullAccessPerm;
        if (actor.role === AppMemberRole.PRIMARY && member.groupRole == AppMemberRole.PARTICIPANT)
            return exceptRolePerm;
        return readOnlyPerm;
    }
    availableRolesToAdd(actor: EUserGroupMemberDto) : AppMemberRole[] {
        if (actor.isOwner) return [AppMemberRole.PARTICIPANT, AppMemberRole.PRIMARY]
        if (actor.role === AppMemberRole.PRIMARY) return [AppMemberRole.PARTICIPANT]
        return []
    }
}

@Injectable()
export class ApiGroupRepo extends GroupRepo {
    private readonly GroupClient = inject(GroupClient);
    loadGroups(pageNumber: number, pageSize: number, sorts: string[], filter: GroupFilter) : Observable<PageDto<EGroupDto>> {
        return  this.GroupClient.many(pageNumber, pageSize, sorts, filter.Name, filter.CreatedAtFrom, filter.CreatedAtTo)
    }
    loadGroupMembers(groupId: string, pageNumber: number, pageSize: number, sorts: string[], filter: GroupMemberFilter) : Observable<PageDto<EGroupMemberDto>> {
        return  this.GroupClient.members(pageNumber, pageSize, sorts, filter.Name, filter.Role, groupId);
    }

    loadGroupsStat() : Observable<GroupStat>{
        return this.GroupClient.groupStat();
    }
    loadUserMember(groupId: string) : Observable<EUserGroupMemberDto> {
        return this.GroupClient.currentMember(groupId);
    }


}

export interface MemberPermission {
    canRename: boolean, canChangeRole: boolean, canDelete: boolean
}
const readOnlyPerm : MemberPermission = {
    canRename: false, canChangeRole: false, canDelete: false
}
const fullAccessPerm : MemberPermission = {
    canRename: true, canChangeRole: true, canDelete: true
}
const exceptRolePerm : MemberPermission = {
    canRename: true, canChangeRole: false, canDelete: true
}
