namespace RoutePlanner.Core.Models;

public class DeliveryRouteResult
{
    public required IReadOnlyList<string> RouteNodeNames { get; init; }
    public required int TotalCost { get; init; }
    public required bool IsReachable { get; init; }
}
