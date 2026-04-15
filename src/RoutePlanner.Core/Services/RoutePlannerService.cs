using DataStructureLibrary.Graph;
using RoutePlanner.Core.Algorithms;
using RoutePlanner.Core.Domain;
using RoutePlanner.Core.Models;

namespace RoutePlanner.Core.Services;

public class RoutePlannerService
{
    private readonly IShortestPathAlgorithm<DeliveryVertexProperty, DeliveryEdgeProperty> _algorithm;

    public RoutePlannerService(IShortestPathAlgorithm<DeliveryVertexProperty, DeliveryEdgeProperty> algorithm)
    {
        _algorithm = algorithm;
    }

    public DeliveryRouteResult FindBestRoute(
        Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph,
        Vertex<DeliveryVertexProperty> source,
        Vertex<DeliveryVertexProperty> destination)
    {
        ShortestPathResult<DeliveryVertexProperty> shortestPaths =
            _algorithm.ComputeShortestPaths(graph, source, edge => edge.TravelCost);

        if (!shortestPaths.Distances.TryGetValue(destination, out int totalCost) || totalCost == int.MaxValue)
        {
            return new DeliveryRouteResult
            {
                RouteNodeNames = [],
                TotalCost = int.MaxValue,
                IsReachable = false
            };
        }

        IReadOnlyList<Vertex<DeliveryVertexProperty>> path = ReconstructPath(shortestPaths, destination);

        return new DeliveryRouteResult
        {
            RouteNodeNames = path.Select(v => v.Property.Name).ToList(),
            TotalCost = totalCost,
            IsReachable = true
        };
    }

    private static IReadOnlyList<Vertex<DeliveryVertexProperty>> ReconstructPath(
        ShortestPathResult<DeliveryVertexProperty> result,
        Vertex<DeliveryVertexProperty> target)
    {
        List<Vertex<DeliveryVertexProperty>> path = [];
        Vertex<DeliveryVertexProperty>? current = target;
        while (current is not null)
        {
            path.Add(current);
            current = result.Previous[current];
        }

        path.Reverse();
        return path;
    }
}
