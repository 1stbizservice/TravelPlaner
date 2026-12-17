using FluentValidation;
using MediatR;
using Tp.Contracts;
using Tp.GroupManagement.GroupScoped;
using Tp.Policies;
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
        RuleForEach(x=> x.Payload.Trips.Added).ChildRules(a=>
        {
            a.RuleFor(t=> t.Location).NotEmpty().MaximumLength(AppLimit.LongNameLimit);
            a.RuleFor(t=> t.DateFrom).GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow));
            a.RuleFor(t=> t.DateTo).GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow));
        });
        RuleForEach(x=>x.Payload.Rooms).ChildRules(r =>
        {
            r.RuleFor(kvp => kvp.Value.Deleted).Empty();
            r.RuleFor(kvp => kvp.Value.Updated).Empty();
            r.RuleForEach(kvp => kvp.Value.Added).ChildRules(a=>
            {

                a.RuleFor(a=> a.Name).NotEmpty().MaximumLength(AppLimit.StandardNameLimit);
                a.RuleFor(a=> a.MemberIds).Must(m=> m.Distinct().Count() == m.Count);

            });

        });
    }
}
public sealed class CreateTourCommandHandler(TripDbContext dbContext, IGSContext gsContext) : IRequestHandler<CreateTourCommand, TourCreatedDto>
{
    public async Task<TourCreatedDto> Handle(CreateTourCommand request, CancellationToken cancellationToken)
    {

        throw new NotImplementedException();
    }
}