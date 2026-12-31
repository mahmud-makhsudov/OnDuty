using OnDuty.Application.Core;

namespace OnDuty.Api.Endpoints;

public static class ErrorMapping
{
    public static IResult ToProblem(this Error error) => Results.Problem(
    detail: error.Message,
    statusCode: error.Kind switch
    {
        ErrorKind.NotFound => StatusCodes.Status404NotFound,
        ErrorKind.Conflict => StatusCodes.Status409Conflict,
        ErrorKind.Validation => StatusCodes.Status400BadRequest,
        ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
        ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
        _ => StatusCodes.Status500InternalServerError,
    });
}
