using DataStructureLibrary.Graph;
using RoutePlanner.Core.Algorithms;
using RoutePlanner.Core.Domain;
using RoutePlanner.Core.Services;

namespace RoutePlanner.Tests;

public class DijkstraTests
{
    [Fact]
    public void FindBestRoute_ReturnsShortestPathAndCost()
    {
        Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph = BuildGraph();
        Vertex<DeliveryVertexProperty> warehouse = graph.HasVertex("Warehouse")!;
        Vertex<DeliveryVertexProperty> customer = graph.HasVertex("Customer")!;

        var algorithm = new DijkstraShortestPathAlgorithm<DeliveryVertexProperty, DeliveryEdgeProperty>();
        var service = new RoutePlannerService(algorithm);

        var result = service.FindBestRoute(graph, warehouse, customer);

        Assert.True(result.IsReachable);
        Assert.Equal(8, result.TotalCost);
        Assert.Equal(["Warehouse", "HubB", "HubA", "Customer"], result.RouteNodeNames);
    }

    [Fact]
    public void FindBestRoute_ReturnsUnreachableWhenNoPathExists()
    {
        Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph = BuildGraph();
        Vertex<DeliveryVertexProperty> isolated = graph.AddVertex("Isolated");
        Vertex<DeliveryVertexProperty> warehouse = graph.HasVertex("Warehouse")!;

        var algorithm = new DijkstraShortestPathAlgorithm<DeliveryVertexProperty, DeliveryEdgeProperty>();
        var service = new RoutePlannerService(algorithm);

        var result = service.FindBestRoute(graph, warehouse, isolated);

        Assert.False(result.IsReachable);
        Assert.Empty(result.RouteNodeNames);
        Assert.Equal(int.MaxValue, result.TotalCost);
    }

    private static Graph<DeliveryVertexProperty, DeliveryEdgeProperty> BuildGraph()
    {
        Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph = new();
        Vertex<DeliveryVertexProperty> warehouse = graph.AddVertex("Warehouse");
        Vertex<DeliveryVertexProperty> hubA = graph.AddVertex("HubA");
        Vertex<DeliveryVertexProperty> hubB = graph.AddVertex("HubB");
        Vertex<DeliveryVertexProperty> customer = graph.AddVertex("Customer");

        SetCost(graph.AddEdge(warehouse, hubA), 4, 0);
        SetCost(graph.AddEdge(warehouse, hubB), 2, 0);
        SetCost(graph.AddEdge(hubB, hubA), 1, 0);
        SetCost(graph.AddEdge(hubA, customer), 5, 0);
        SetCost(graph.AddEdge(hubB, customer), 10, 0);

        return graph;
    }

    private static void SetCost(
        Edge<Vertex<DeliveryVertexProperty>, DeliveryEdgeProperty>? edge,
        int distance,
        int penalty)
    {
        if (edge is null)
        {
            throw new InvalidOperationException("Expected edge was not created.");
        }

        edge.Property.DistanceKm = distance;
        edge.Property.TrafficPenalty = penalty;
    }
}
