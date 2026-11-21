using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Commands;

public record WriteGroupCommand(GroupWriteDto payload) : IRequest<CreatedDto>;
