using Mediator;
using OnDuty.Application.Duty.Queries;

namespace OnDuty.Api.Endpoints;

public static class DutyEndpoints
{
    public static void MapDutyEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/restaurants/{slug}/on-duty", GetOnDutyNow);
    }

    private static async Task<IResult> GetOnDutyNow(string slug, IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOnDutyNowQuery(slug), cancellationToken);

        return result.IsSuccess ? Results.Ok(result.Value) : result.Error!.ToProblem();
    }
}

