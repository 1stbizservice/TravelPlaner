namespace Tp.Policies;

public static class SystemLimit
{
    public const int UserNameLimit = 40;
    public const int GroupNameLimit = 100;
    public const int GroupDescriptionLimit = 500;
}

public enum AppEntity
{
    Group, GroupMember, Tour, Trip, Room
}