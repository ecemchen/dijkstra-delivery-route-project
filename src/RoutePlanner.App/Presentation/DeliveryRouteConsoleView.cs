using DataStructureLibrary.Graph;
using RoutePlanner.Core.Domain;
using RoutePlanner.Core.Models;

namespace RoutePlanner.App.Presentation;

public class DeliveryRouteConsoleView
{
    public void PrintGraphOverview(Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph)
    {
        Console.WriteLine("=== Delivery Route Graph ===");
        Console.WriteLine("Vertices:");
        foreach (Vertex<DeliveryVertexProperty> vertex in graph.GetVertices())
        {
            Console.WriteLine($"- {vertex.Property.Name} ({vertex.Property.ZoneCode})");
        }

        Console.WriteLine("Edges:");
        foreach (Edge<Vertex<DeliveryVertexProperty>, DeliveryEdgeProperty> edge in graph.GetEdges())
        {
            Console.WriteLine(
                $"- {edge.Property.Source?.Property.Name} -> {edge.Property.Target?.Property.Name} " +
                $"(cost={edge.Property.TravelCost})");
        }

        Console.WriteLine();
    }

    public void PrintRouteResult(DeliveryRouteResult result, string sourceName, string destinationName)
    {
        Console.WriteLine($"=== Shortest Route: {sourceName} -> {destinationName} ===");

        if (!result.IsReachable)
        {
            Console.WriteLine("No route found.");
            return;
        }

        Console.WriteLine($"Route: {string.Join(" -> ", result.RouteNodeNames)}");
        Console.WriteLine($"Total Cost: {result.TotalCost}");
    }
}
