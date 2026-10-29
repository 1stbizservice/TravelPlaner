using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Tp.AuthenScheme.Policies;
using Tp.Cqrs.Common.Queries;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Cqrs.Queries;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using TP.EF.OrderExtension.Types;

namespace Tp.GroupManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class GroupController(ISender sender) : ControllerBase
{
    [HttpGet("", Name = "Many")]
    [Authorize(Policy = Policies.SOFT)]
    public async Task<ActionResult<PageResultDto<GroupDto>>> GetGroups(int PageNumber, int PageSize, [FromQuery] IReadOnlyList<SortTerm>? Sorts, [FromQuery] GetGroupQueryFilter Filter, CancellationToken ct)
    {
        return await sender.Send(new GetGroupQuery(PageNumber, PageSize, Sorts ?? [], Filter ), ct);
    }
     [HttpGet("stat", Name = "GroupStat")]
    [Authorize(Policy = Policies.SOFT)]
    public async Task<ActionResult<GroupStatDto>> GetGroupStat(CancellationToken ct)
    {
        return await sender.Send(new GetGroupStatQuery(), ct);;
    }
    [HttpGet("{GroupId}", Name = "Single")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<GroupDto>> GetGroupWithId(int PageNumber, int PageSize, [FromQuery] IReadOnlyList<SortTerm>? Sorts,CancellationToken ct)
    {
        var result =  await sender.Send(new GetGroupQuery(PageNumber, PageSize, Sorts ?? [], new GetGroupQueryFilter(null, null, null) ), ct);
        if (result.Payload.Count > 0)
            return result.Payload.First();
        throw new NotFoundException("groupId is invalid ");
    }

    [HttpGet("{GroupId}/Members")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<PageResultDto<GroupMemberDto>>> GetGroupMembers(int PageNumber, int PageSize, [FromQuery] IReadOnlyList<SortTerm>? Sorts, [FromQuery] GetGroupMemberQueryFilter Filter, CancellationToken ct)
    {
        return await sender.Send(new GetGroupMemberQuery(PageNumber, PageSize, Sorts ?? [], Filter), ct);
    }
    [HttpGet("{GroupId}/Member", Name = "CurrentMember")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<UserGroupMemberDto>> GetUserMember(CancellationToken ct)
    {
        return await sender.Send(new GetUserGroupMemberQuery(), ct);
    }



    [HttpPost("AddNewGroup")]
    [Authorize(Policy = Policies.STRICT)]
    public StatusCodeHttpResult AddNewGroup()
    {

        return TypedResults.StatusCode(StatusCodes.Status201Created);
    }
}