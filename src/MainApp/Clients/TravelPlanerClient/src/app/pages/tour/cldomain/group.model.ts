import {AppMemberRole} from "../../../api/generated-client";

export interface Group {
    id: string, name: string, description: string, totalMembers: number, createdAt: Date
}
export interface GroupMember {
    id: string, name: string, groupId: string, groupRole: GroupRole
}

export type GroupRole = AppMemberRole;
