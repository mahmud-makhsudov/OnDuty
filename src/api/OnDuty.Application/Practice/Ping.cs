using Mediator;
using OnDuty.Application.Core;

namespace OnDuty.Application.Practice;

public record Ping(string Name) : IQuery<Result<string>>;

public class PingHandler : IQueryHandler<Ping, Result<string>>
{
    public ValueTask<Result<string>> Handle(Ping query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Name))
        {
            return ValueTask.FromResult(Result<string>.Failure(new Error(ErrorKind.Validation, "A name is required.")));
        }

        return ValueTask.FromResult(Result<string>.Success($"Hello, {query.Name}"));
    }
}
