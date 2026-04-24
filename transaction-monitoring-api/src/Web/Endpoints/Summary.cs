using transaction_monitoring_api.Application.Transactions.Queries.GetSummary;

namespace transaction_monitoring_api.Web.Endpoints;

/// <summary>
/// Dashboard aggregate statistics: <c>GET /api/summary</c>.
/// </summary>
public sealed class Summary : IEndpointGroup
{
    public static string? RoutePrefix => "/api/summary";

    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet(GetSummary)
            .WithSummary("Total count, total amount, and breakdowns by risk level and status.");
    }

    private static Task<SummaryDto> GetSummary(ISender sender, CancellationToken cancellationToken)
        => sender.Send(new GetSummaryQuery(), cancellationToken);
}
