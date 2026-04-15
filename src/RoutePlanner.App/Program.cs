using DataStructureLibrary.Graph;
using RoutePlanner.Core.Algorithms;
using RoutePlanner.Core.Domain;
using RoutePlanner.Core.Services;
using RoutePlanner.App.Presentation;
using RoutePlanner.App.Scenarios;

Graph<DeliveryVertexProperty, DeliveryEdgeProperty> graph = DeliveryScenarioBuilder.BuildSampleGraph();
Vertex<DeliveryVertexProperty> warehouse = graph.HasVertex("Warehouse")
    ?? throw new InvalidOperationException("Warehouse vertex not found.");
Vertex<DeliveryVertexProperty> customer = graph.HasVertex("Customer")
    ?? throw new InvalidOperationException("Customer vertex not found.");

var algorithm = new DijkstraShortestPathAlgorithm<DeliveryVertexProperty, DeliveryEdgeProperty>();
var service = new RoutePlannerService(algorithm);
var view = new DeliveryRouteConsoleView();

view.PrintGraphOverview(graph);
var result = service.FindBestRoute(graph, warehouse, customer);
view.PrintRouteResult(result, warehouse.Property.Name, customer.Property.Name);
