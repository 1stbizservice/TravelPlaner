export interface Group {
    id: string, name: string, description: string, totalMembers: number, createdAt: Date
}
export interface GroupMember {
    id: string, name: string, groupId: string
}
