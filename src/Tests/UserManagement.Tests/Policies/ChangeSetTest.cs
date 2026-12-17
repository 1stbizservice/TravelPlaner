using Tp.Policies;
using Tp.Contracts;
using Tp.UserManagement.Tests.Infrastructure;
using Tp.GroupManagement.Dto;

namespace Tp.UserManagement.Tests.Policies;
[Collection(ApiCollection.Name)]
[Trait("Category", "ChangeSet")]
public sealed class ChangeSetTest(TestFactory app) : DbTestBase(app)
{
    // D. Member names
    [Theory]
    [InlineData(0, "Ann", "Bob")]
    [InlineData(1, "Ann", "ann")]      // case
    [InlineData(1, "Ann", " Ann ")]    // spaces
    [InlineData(1, "Ann", "   ")]      // blank
    [InlineData(1, "Ann", "")]
    public void Member_names(int invalidCount, params string[] names)
    {
        Assert.Equal(invalidCount, UserNamePolicy.FindInvalidNames(names).Count);
    }

    [Fact]
    public void Member_name_length_limit_is_inclusive()
    {
        Assert.Empty(UserNamePolicy.FindInvalidNames([new string('a', AppLimit.ShortNameLimit)]));
        Assert.Single(UserNamePolicy.FindInvalidNames([new string('a', AppLimit.ShortNameLimit + 1)]));
    }

    [Fact]
    public void FindDuplicates_reports_each_repeated_id_once()
    {
        var a = Guid.NewGuid(); var b = Guid.NewGuid();
        Assert.Equal([a], ChangeSetHelper.FindDuplicates([a, b, a, a]));
    }
    [Fact]
    public void Merge_removes_deleted_replaces_updated_appends_added()
    {
        static GroupMemberWriteDto NewMember(Guid id, string n) => new(id, n, AppMemberRole.PARTICIPANT, null);
        var keep = NewMember(Guid.NewGuid(), "Keep");
        var drop = NewMember(Guid.NewGuid(), "Drop");
        var edit = NewMember(Guid.NewGuid(), "Old");
        var merged = ChangeSetHelper.Merge([keep, drop, edit],
            new ChangeSet<GroupMemberWriteDto>([NewMember(Guid.NewGuid(), "New")], [edit with { Name = "Edited" }], [drop.Id]));
        Assert.Equal(["Keep", "Edited", "New"], merged.Select(m => m.Name));
    }
}
