using Mediator;
using OnDuty.Application.Schedules.Queries;

namespace OnDuty.Api.Endpoints;

public static class ScheduleEndpoints
{
    public static void MapScheduleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/restaurants/{slug}/schedule", GetWeekSchedule);
    }

    private static async Task<IResult> GetWeekSchedule(string slug, DateOnly? week, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWeekScheduleQuery(slug, week), cancellationToken);

        return result.IsSuccess ? Results.Ok(result.Value) : result.Error!.ToProblem();
    }
}
