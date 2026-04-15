using DataStructureLibrary.Graph;
using RoutePlanner.Core.Domain;

namespace RoutePlanner.App.Scenarios;

public static class DeliveryScenarioBuilder
{
    public static Graph<DeliveryVertexProperty, DeliveryEdgeProperty> BuildSampleGraph()
    {
        Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph = new();

        Vertex<DeliveryVertexProperty> warehouse = graph.AddVertex("Warehouse");
        warehouse.Property.ZoneCode = "Z0";
        Vertex<DeliveryVertexProperty> hubA = graph.AddVertex("HubA");
        hubA.Property.ZoneCode = "Z1";
        Vertex<DeliveryVertexProperty> hubB = graph.AddVertex("HubB");
        hubB.Property.ZoneCode = "Z1";
        Vertex<DeliveryVertexProperty> customer = graph.AddVertex("Customer");
        customer.Property.ZoneCode = "Z2";

        // Note: This sample is intentionally directed; reverse edges are added only when explicitly defined.
        SetRouteCost(graph.AddEdge(warehouse, hubA), distanceKm: 4, trafficPenalty: 0);
        SetRouteCost(graph.AddEdge(warehouse, hubB), distanceKm: 2, trafficPenalty: 0);
        SetRouteCost(graph.AddEdge(hubB, hubA), distanceKm: 1, trafficPenalty: 0);
        SetRouteCost(graph.AddEdge(hubA, customer), distanceKm: 5, trafficPenalty: 0);
        SetRouteCost(graph.AddEdge(hubB, customer), distanceKm: 10, trafficPenalty: 0);

        return graph;
    }

    private static void SetRouteCost(
        Edge<Vertex<DeliveryVertexProperty>, DeliveryEdgeProperty>? edge,
        int distanceKm,
        int trafficPenalty)
    {
        if (edge is null)
        {
            throw new InvalidOperationException("Expected edge was not created.");
        }

        edge.Property.DistanceKm = distanceKm;
        edge.Property.TrafficPenalty = trafficPenalty;
    }
}
