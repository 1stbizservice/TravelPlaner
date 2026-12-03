namespace Tp.Policies;

public static class AppLimit
{
    public const int UserNameLimit = 40;
    public const int GroupNameLimit = 100;
    public const int GroupDescriptionLimit = 500;
}

public enum AppEntity
{
    Group, GroupMember, Tour, Trip, Room
}

public static class UserNamePolicy
{

    public static IReadOnlyList<string> FindInvalidNames(IEnumerable<string> names, int maxLength = AppLimit.UserNameLimit, IEqualityComparer<string>? comparer = null )
    {
        comparer ??= StringComparer.OrdinalIgnoreCase;
        var seen = new HashSet<string> (comparer);
        var invalids = new List<string>();
        foreach(var name in names)
        {
            var trimmed = name.Trim();
            if(String.IsNullOrWhiteSpace(trimmed))
            {
                invalids.Add(name);
                continue;
            }
            if(trimmed.Length > maxLength)
            {
                invalids.Add(name);
                continue;
            }
            if (!seen.Add(trimmed))
            {
                invalids.Add(name);
                continue;
            }
        }
        return invalids;
    }
}