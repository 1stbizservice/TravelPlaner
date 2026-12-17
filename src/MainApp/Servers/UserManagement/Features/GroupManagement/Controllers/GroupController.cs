using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Tp.AuthenScheme.Policies;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Cqrs.Commands;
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
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<PageResultDto<GroupReadDto>>> GetGroups(int PageNumber, int PageSize, [FromQuery] IReadOnlyList<SortTerm>? Sorts, [FromQuery] GetGroupQueryFilter Filter, CancellationToken ct)
    {
        return await sender.Send(new GetGroupQuery(PageNumber, PageSize, Sorts ?? [], Filter ), ct);
    }
     [HttpGet("Stat", Name = "GroupStat")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<GroupReadStatDto>> GetGroupStat(CancellationToken ct)
    {
        return await sender.Send(new GetGroupStatQuery(), ct);;
    }
    [HttpGet("{GroupId:guid}", Name = "Single")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<GroupReadDto>> GetGroupWithId(CancellationToken ct)
    {
        var result =  await sender.Send(new GetGroupQuery(1, 10,  [], new GetGroupQueryFilter(null, null, null) ), ct);
       return result.Payload.FirstOrDefault() ?? throw new NotFoundException("Group is deleted or modified");
    }

    [HttpGet("{GroupId:guid}/Members")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<PageResultDto<GroupMemberReadDto>>> GetGroupMembers(int PageNumber, int PageSize, [FromQuery] IReadOnlyList<SortTerm>? Sorts, [FromQuery] GetGroupMemberQueryFilter Filter, CancellationToken ct)
    {
        return await sender.Send(new GetGroupMemberQuery(PageNumber, PageSize, Sorts ?? [], Filter), ct);
    }
    [HttpGet("{GroupId:guid}/Member", Name = "CurrentMember")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<UserGroupMemberDto>> GetUserMember(CancellationToken ct)
    {
        return await sender.Send(new GetUserGroupMemberQuery(), ct);
    }


    [HttpPost("", Name = "CreateGroup")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    public async Task<ActionResult<GroupCreatedDto>> Create([FromBody] GroupWriteDto payload, CancellationToken ct)
    {
        //only Added has value, Updated and Deleted must be empty
        var result =  await sender.Send(new CreateGroupCommand(payload), ct);
        return CreatedAtAction(nameof(GetGroupWithId), new {GroupId = result.Id }, result);
    }

    [HttpPatch("{GroupId:guid}", Name = "UpdateGroup")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    [GroupScoped]
    public async Task<ActionResult> Update([FromBody] GroupWriteDto payload, Guid GroupId, CancellationToken ct)
    {
        //await Task.Delay(TimeSpan.FromSeconds(5), ct);
        var result =  await sender.Send(new UpdateGroupCommand(payload), ct);
        return NoContent();
    }

    [HttpDelete("{GroupId:guid}",  Name = "DeleteGroup")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    [GroupScoped]
    public async Task<ActionResult> Delete(Guid GroupId, CancellationToken ct)
    {
        await sender.Send(new DeleteGroupCommand(GroupId), ct);
        return NoContent();
    }

}