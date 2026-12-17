using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.Policies;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Commands;

public record WriteGroupCommand(GroupWriteDto Payload) : IRequest<GroupCreatedDto>;

public class WriteGroupCommandValidator<T> : AbstractValidator<T> where T: WriteGroupCommand
{
    public WriteGroupCommandValidator()
    {
        RuleFor(x=> x.Payload.Name).NotEmpty().MaximumLength(AppLimit.GroupNameLimit).When(x=> x.Payload.Name is not null);
        RuleFor(x=>x.Payload.Description).NotEmpty().MaximumLength(AppLimit.GroupDescriptionLimit).When(x=> x.Payload.Description is not null);
    }
}

