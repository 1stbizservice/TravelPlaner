import {AppMemberRole} from "../../../api/generated-client";
import {MemberPermission} from "./group.repo";

export interface Group {
    id: string, name: string, description: string, totalMembers: number, createdAt: Date
}
export interface GroupMember {
    id: string, name: string, groupId: string, groupRole: GroupRole
}
export interface DraftGroupMember extends  Omit<GroupMember, 'groupId'>, MemberPermission  {
     index: number
}
export type GroupRole = AppMemberRole;
