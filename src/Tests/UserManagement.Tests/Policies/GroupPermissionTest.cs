using Tp.Policies;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.Policies;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupPermission")]
public sealed class GroupPermissionTest(TestFactory app) : DbTestBase(app)
{
    private const int User = 1;
    private const int Other = 2;
    private static Actor ThisUser(GroupActorRole role)=> new(role, 1);
    [Theory]
    //          role                     edit group  delete group  create/update tour
    [InlineData(GroupActorRole.Owner,       true,       true,               true)]
    [InlineData(GroupActorRole.Primary,     true,       false,              true)]
    [InlineData(GroupActorRole.Participant, false,      false,              false)]
    public void Group_and_tour_actions(GroupActorRole role, bool edit, bool deleteGroup, bool writeTour)
    {
        Assert.Equal(edit, GroupPermission.CanEditGroup(ThisUser(role)));
        Assert.Equal(deleteGroup, GroupPermission.CanDeleteGroup(ThisUser(role)));
        Assert.Equal(writeTour, GroupPermission.CanWriteTour(ThisUser(role)));
    }

    [Theory]
    [InlineData(GroupActorRole.Owner,       AppMemberRole.PRIMARY,     true)]
    [InlineData(GroupActorRole.Owner,       AppMemberRole.PARTICIPANT, true)]
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PARTICIPANT, true)]
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PRIMARY,     false)]
    [InlineData(GroupActorRole.Participant, AppMemberRole.PARTICIPANT, false)]
    public void Add_member(GroupActorRole role, AppMemberRole newRole, bool ok)
    {
        Assert.Equal(ok, GroupPermission.CanAddMember(ThisUser(role), newRole));

    }

    [Theory]
    //          actor                      target role               byMe   isOwner rename role   delete
    [InlineData(GroupActorRole.Owner,       AppMemberRole.PARTICIPANT, false, false, true,  true,  true )]
    [InlineData(GroupActorRole.Owner,       AppMemberRole.PRIMARY,     false, false, true,  true,  true )]
    [InlineData(GroupActorRole.Owner,       AppMemberRole.PRIMARY,     true,  true,  true,  false, false)] // own row
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PARTICIPANT, true,  false, true,  false, true )] // own participant
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PARTICIPANT, false, false, false, false, false)] // someone else's
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PRIMARY,     true,  false, false, false, false)] // added, later promoted
    [InlineData(GroupActorRole.Primary,     AppMemberRole.PRIMARY,     false, true,  false, false, false)] // the owner
    [InlineData(GroupActorRole.Participant, AppMemberRole.PARTICIPANT, true,  false, false, false, false)]
    public void Member_actions(GroupActorRole role, AppMemberRole targetRole, bool createdByMe, bool isOwner, bool canRename, bool canChangeRole, bool canDelete)
    {
        var target = new MemberTarget(Guid.NewGuid(), targetRole, createdByMe ? User : Other, isOwner);
        Assert.Equal(canRename, GroupPermission.CanChangeName(ThisUser(role), target) );
        Assert.Equal(canChangeRole, GroupPermission.CanChangeRole(ThisUser(role), target) );
        Assert.Equal(canDelete, GroupPermission.CanDeleteMember(ThisUser(role), target));
    }


}