using Mediator;
using Microsoft.EntityFrameworkCore;
using OnDuty.Application.Core;
using OnDuty.Application.Interfaces;
using OnDuty.Application.Schedules.DTOs;
using OnDuty.Domain.Duty;
using OnDuty.Domain.Scheduling;

namespace OnDuty.Application.Schedules.Queries;

public record GetWeekScheduleQuery(string RestaurantSlug, DateOnly? Date) : IQuery<Result<WeekScheduleDto>>;

public class GetWeekScheduleHandler(IAppDbContext context, TimeProvider timeProvider)
    : IQueryHandler<GetWeekScheduleQuery, Result<WeekScheduleDto>>
{
    public async ValueTask<Result<WeekScheduleDto>> Handle(GetWeekScheduleQuery query, CancellationToken cancellationToken)
    {
        var restaurant = await context.Restaurants
            .AsNoTracking()
            .SingleOrDefaultAsync(restaurant => restaurant.Slug == query.RestaurantSlug, cancellationToken);

        if (restaurant is null)
        {
            return Result<WeekScheduleDto>.Failure(new Error(ErrorKind.NotFound, "The restaurant was not found."));
        }

        var today = DateOnly.FromDateTime(timeProvider.LocalNow(restaurant));
        var weekStart = Week.StartOf(query.Date ?? today);

        var shifts = await context.Shifts
            .AsNoTracking()
            .Where(shift => shift.RestaurantId == restaurant.Id
                && shift.Date >= weekStart
                && shift.Date < weekStart.AddDays(7))
            .Join(
                context.Managers.Where(manager => manager.IsActive),
                shift => shift.ManagerId,
                manager => manager.Id,
                (shift, manager) => new ManagerShift(manager, shift))
            .ToListAsync(cancellationToken);

        var roles = Enumerable.Range(0, 7)
            .SelectMany(day => DayRoles.For(restaurant, shifts, weekStart.AddDays(day)))
            .ToList();

        var openingShiftIds = roles
            .SelectMany(areaRoles => areaRoles.Openers)
            .Select(opener => opener.Shift.Id)
            .ToHashSet();

        var closingShiftIds = roles
            .SelectMany(areaRoles => areaRoles.Closers)
            .Select(closer => closer.Shift.Id)
            .ToHashSet();

        var weekShifts = shifts
            .OrderBy(managerShift => managerShift.Shift.Date)
            .ThenBy(managerShift => managerShift.Shift.Start)
            .ThenBy(managerShift => managerShift.Manager.Name)
            .Select(managerShift => new ScheduledShiftDto(
                managerShift.Manager.Name,
                managerShift.Manager.Area,
                managerShift.Shift.Date,
                managerShift.Shift.Start,
                managerShift.Shift.End,
                openingShiftIds.Contains(managerShift.Shift.Id),
                closingShiftIds.Contains(managerShift.Shift.Id)));

        return Result<WeekScheduleDto>.Success(new WeekScheduleDto(restaurant.Name, today, weekStart, [.. weekShifts]));
    }
}
