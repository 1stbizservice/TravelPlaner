using FluentValidation;
using MediatR;
using Tp.Contracts;
using Tp.GroupManagement.GroupScoped;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Data;

namespace Tp.TripManagement.Cqrs.Commands;

public sealed record CreateTourCommand(TourWriteDto Payload) : WriteTourCommand(Payload);
public sealed class CreateTourCommandValidator : WriteTourCommandValidator<CreateTourCommand>
{
    public CreateTourCommandValidator()
    {
        RuleFor(x=>x.Payload.Name).NotNull().NotEmpty();
        RuleFor(x=>x.Payload.Trips.Updated).Empty();
        RuleFor(x=>x.Payload.Trips.Deleted).Empty();
        RuleForEach(x=>x.Payload.Rooms.Values).ChildRules(r =>
        {
            r.RuleFor(cs => cs.Deleted).Empty();
            r.RuleFor(cs => cs.Updated).Empty();
        });
        RuleFor(x=>x.Payload.Trips.Deleted).NotEmpty();
    }
}
public sealed class CreateTourCommandHandler(TripDbContext dbContext, IGSContext gsContext) : IRequestHandler<CreateTourCommand, TourCreatedDto>
{
    public async Task<TourCreatedDto> Handle(CreateTourCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}