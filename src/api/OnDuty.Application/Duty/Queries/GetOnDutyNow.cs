using Mediator;
using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Core;
using OnDuty.Application.Duty.DTOs;
using OnDuty.Application.Interfaces;
using OnDuty.Domain.Duty;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Duty.Queries;

public record GetOnDutyNowQuery(string RestaurantSlug) : IQuery<Result<OnDutyNowDto>>;

public class GetOnDutyNowHandler(IAppDbContext context, TimeProvider timeProvider)
    : IQueryHandler<GetOnDutyNowQuery, Result<OnDutyNowDto>>
{
    public async ValueTask<Result<OnDutyNowDto>> Handle(GetOnDutyNowQuery query, CancellationToken cancellationToken)
    {
        var restaurant = await context.Restaurants
            .AsNoTracking()
            .SingleOrDefaultAsync(restaurant => restaurant.Slug == query.RestaurantSlug, cancellationToken);

        if (restaurant is null)
        {
            return Result<OnDutyNowDto>.Failure(new Error(ErrorKind.NotFound, "The restaurant was not found."));
        }

        var localNow = timeProvider.LocalNow(restaurant);
        var today = DateOnly.FromDateTime(localNow);

        var shifts = await context.Shifts
            .AsNoTracking()
            .Where(shift => shift.RestaurantId == restaurant.Id
                && shift.Date >= today.AddDays(-1)
                && shift.Date <= today.AddDays(7))
            .Join(context.Managers, shift => shift.ManagerId, manager => manager.Id, (shift, manager) => new ManagerShift(manager, shift))
            .ToListAsync(cancellationToken);

        var currentlyOnDuty = OnDutyCalculator.CurrentlyOnDuty(restaurant, shifts, localNow)
            .Select(managerShift => ToOnDutyManager(managerShift, shifts, localNow));

        var nextUp = OnDutyCalculator.NextUp(restaurant, shifts, localNow)
            .Select(managerShift => managerShift.ToUpcomingDto());

        return Result<OnDutyNowDto>.Success(new OnDutyNowDto(restaurant.Name, today, [.. currentlyOnDuty], [.. nextUp]));
    }

    private static OnDutyManagerDto ToOnDutyManager(ManagerShift managerShift, IReadOnlyList<ManagerShift> shifts, DateTime localNow)
    {
        var handover = HandoverCalculator.For(managerShift, shifts, localNow);

        return new OnDutyManagerDto(
            managerShift.Manager.Name,
            managerShift.Manager.Area,
            managerShift.Shift.Date,
            managerShift.Shift.Start,
            managerShift.Shift.End,
            managerShift.Manager.PhoneNumber,
            handover is null ? null : new HandoverDto([.. handover.TakingOver.Select(successor => successor.Manager.Name)]));
    }
}
