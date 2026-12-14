using System.Net;
using System.Net.Http.Json;
using Tp.Cqrs.Common.Queries;
using Tp.GroupManagement.Dto;
using Tp.Policies;
using Tp.UserManagement.Tests.Infrastructure;

namespace Tp.UserManagement.Tests.GroupManagement;

public partial class GroupWriteTest
{
[Fact]
    public async Task Create_and_delete_group_satisfy_permission()
    {
        var (owner, client, groupId, members) = await OwnerWithGroupAsync(["Ann", "Bob", "Carl"]);
        var primary = await App.CreateUserAsync("primary@mail.com", role: AppMemberRole.PRIMARY, name: "Primary");
        var participant = await App.CreateUserAsync("participant@mail.com", role: AppMemberRole.PARTICIPANT, name: "Participant");
        await LinkAsync(MemberOfName(members, "Ann").Id, primary.Id, AppMemberRole.PRIMARY);
        await LinkAsync(MemberOfName(members, "Bob").Id, participant.Id, AppMemberRole.PARTICIPANT);

        (client, _) = await App.AuthenticatedClientAsync(participant);
        var res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

        (client, _) = await App.AuthenticatedClientAsync(primary);
        res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

        (client, _) = await App.AuthenticatedClientAsync(owner);
        res = await DeleteGroupAsync(client, groupId);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var page = await client.GetFromJsonAsync<PageResultDto<GroupReadDto>>(
        $"/api/Group?PageNumber=1&PageSize=50");

        var groups = page!.Payload
                              .OrderBy(g => g.Name).ToList();

        Assert.Empty(groups);


        var count = await GroupsOwnedInDbAsync(owner.Id);
        Assert.Equal(0, count);

        res = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, $"/api/Group/{groupId}/Members?PageNumber=1&PageSize=50"));
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }


}