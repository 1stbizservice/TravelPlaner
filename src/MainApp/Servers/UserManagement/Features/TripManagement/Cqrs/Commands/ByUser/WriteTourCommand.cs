using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.Policies;
using Tp.TripManagement.Cqrs.Dtos;

namespace Tp.TripManagement.Cqrs.Commands;

public record WriteTourCommand(TourWriteDto Payload) : IRequest<TourCreatedDto>;

public class WriteTourCommandValidator<T> : AbstractValidator<T> where T : WriteTourCommand
{
    public WriteTourCommandValidator()
    {
        RuleFor(x=> x.Payload.Name).NotEmpty().MaximumLength(AppLimit.StandardNameLimit).When(x=> x.Payload.Name is not null);
    }
}