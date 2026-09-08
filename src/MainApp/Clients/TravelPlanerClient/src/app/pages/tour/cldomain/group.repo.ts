import {inject, Injectable} from "@angular/core";
import {Group, GroupMember} from "./group.model";
import {GroupClient, GroupDto, GroupMemberDto} from "../../../api/generated-client";
import {EntityConvert, PageDto} from "./contracts";
import {Observable} from "rxjs";

export interface EGroupDto extends  GroupDto{}
export interface EGroupMemberDto extends GroupMemberDto{}

export type GroupFilter = {
    Name?: string, CreatedAtFrom?: Date, CreatedAtTo?: Date
}
export enum GroupSort {CreatedAtAsc='CreateAt', CreatedAtDesc = '-CreatedAt',  Name='Name'}

export type GroupMemberFilter = {}
export enum GroupMemberSort { Name='Name'}


@Injectable()
export class GroupRepo {
    private readonly GroupClient = inject(GroupClient);
    loadGroups(pageNumber: number, pageSize: number, sorts: string[], filter: GroupFilter) : Observable<PageDto<EGroupDto>> {
        return  this.GroupClient.many(pageNumber, pageSize, sorts, filter.Name, filter.CreatedAtFrom, filter.CreatedAtTo)
    }
    loadGroupMembers(groupId: string, pageNumber: number, pageSize: number, sorts: string[]) : Observable<PageDto<EGroupMemberDto>> {
        return  this.GroupClient.members(pageNumber, pageSize, sorts,groupId);
    }
    groupEntityConverter : EntityConvert<Group, GroupDto> = (pl: GroupDto) => ({id: pl.id, name: pl.name, description: pl.description, totalMembers: pl.totalMembers, createdAt: pl.createdAt})
    groupMemberEntityConverter : EntityConvert<GroupMember, EGroupMemberDto> = (pl: EGroupMemberDto) => ({id: pl.id, name: pl.name, groupId: pl.groupId})
}
