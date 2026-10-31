using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tp.GroupManagement.Models.Group;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.GroupManagement;

[Collection(ApiCollection.Name)]
[Trait("Category", "GroupTest")]
public class GroupTest(TestFactory app) : DbTestBase(app)
{
    [Fact]
    public async Task Insert_2_members_same_user_of_1_group_expect_throw_constraint_err()
    {
        var owner = await App.CreateUserAsync("owner@mail.com");
        var user = await App.CreateUserAsync();
        var member1 = new AppGroupMember() { UserId = user.Id};
        var member2 = new AppGroupMember() { UserId = user.Id};

        var exp = await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
             var group = await App.CreateAndInsertGroupAsync(owner, member1, member2);
        });
        var pg = Assert.IsType<PostgresException>(exp.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, pg.SqlState);
        Assert.Equal("IX_Members_UserId_GroupId", pg.ConstraintName);

    }
}