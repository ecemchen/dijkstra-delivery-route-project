# Class Diagram (Architecture Baseline)

This diagram is the source-of-truth architecture for implementation alignment.

```mermaid
classDiagram
direction LR

class BasicVertexProperty {
  +uint Id
  +string Name
}

class BasicEdgeProperty~TVertex~ {
  +uint Id
  +TVertex Source
  +TVertex Target
}

class Vertex~TVertexProperty~ {
  +TVertexProperty Property
  +Vertex(string name)
  +ToString() string
}

class Edge~TVertex,TEdgeProperty~ {
  +TEdgeProperty Property
  +Edge(TVertex source, TVertex target)
  +ToString() string
}

class Graph~TVertexProperty,TEdgeProperty~ {
  -LinkedList~Vertex~TVertexProperty~~ _vertices
  -LinkedList~Edge~Vertex~TVertexProperty~,TEdgeProperty~~ _edges
  +Graph()
  +AddVertex(string name) Vertex~TVertexProperty~
  +RemoveVertex(string name) void
  +HasVertex(string name) Vertex~TVertexProperty~
  +AddEdge(Vertex~TVertexProperty~ source, Vertex~TVertexProperty~ target) Edge~Vertex~TVertexProperty~,TEdgeProperty~
  +RemoveEdge(Vertex~TVertexProperty~ source, Vertex~TVertexProperty~ target) void
  +HasEdge(Vertex~TVertexProperty~ source, Vertex~TVertexProperty~ target) Edge~Vertex~TVertexProperty~,TEdgeProperty~
  +GetVertices() IEnumerable~Vertex~TVertexProperty~~
  +GetEdges() IEnumerable~Edge~Vertex~TVertexProperty~,TEdgeProperty~~
}

class DeliveryVertexProperty {
  +string ZoneCode
}

class DeliveryEdgeProperty {
  +int DistanceKm
  +int TrafficPenalty
  +int TravelCost
}

class IShortestPathAlgorithm~TVertexProperty,TEdgeProperty~ {
  <<interface>>
  +ComputeShortestPaths(graph, source) ShortestPathResult~TVertexProperty~
}

class DijkstraShortestPathAlgorithm~TVertexProperty,TEdgeProperty~ {
  +ComputeShortestPaths(graph, source) ShortestPathResult~TVertexProperty~
  +ReconstructPath(result, target) IReadOnlyList~Vertex~TVertexProperty~~
}

class ShortestPathResult~TVertexProperty~ {
  +IReadOnlyDictionary~Vertex~TVertexProperty~,int~ Distances
  +IReadOnlyDictionary~Vertex~TVertexProperty~,Vertex~TVertexProperty~~~ Previous
}

class RoutePlannerService {
  -IShortestPathAlgorithm~DeliveryVertexProperty,DeliveryEdgeProperty~ _algorithm
  +RoutePlannerService(algorithm)
  +FindBestRoute(graph, source, destination) DeliveryRouteResult
}

class DeliveryRouteResult {
  +IReadOnlyList~string~ RouteNodeNames
  +int TotalCost
  +bool IsReachable
}

class DeliveryScenarioBuilder {
  +BuildSampleGraph() Graph~DeliveryVertexProperty,DeliveryEdgeProperty~
}

class DeliveryRouteConsoleView {
  +PrintGraphOverview(graph) void
  +PrintRouteResult(result) void
}

BasicVertexProperty <|-- DeliveryVertexProperty
BasicEdgeProperty~Vertex~DeliveryVertexProperty~~ <|-- DeliveryEdgeProperty

Vertex~TVertexProperty~ --> BasicVertexProperty : uses
Edge~TVertex,TEdgeProperty~ --> BasicEdgeProperty~TVertex~ : uses
Graph~TVertexProperty,TEdgeProperty~ --> Vertex~TVertexProperty~ : contains
Graph~TVertexProperty,TEdgeProperty~ --> Edge~Vertex~TVertexProperty~,TEdgeProperty~ : contains

IShortestPathAlgorithm~TVertexProperty,TEdgeProperty~ <|.. DijkstraShortestPathAlgorithm~TVertexProperty,TEdgeProperty~
DijkstraShortestPathAlgorithm~TVertexProperty,TEdgeProperty~ --> Graph~TVertexProperty,TEdgeProperty~
DijkstraShortestPathAlgorithm~TVertexProperty,TEdgeProperty~ --> ShortestPathResult~TVertexProperty~

RoutePlannerService --> IShortestPathAlgorithm~DeliveryVertexProperty,DeliveryEdgeProperty~
RoutePlannerService --> DeliveryRouteResult
DeliveryScenarioBuilder --> Graph~DeliveryVertexProperty,DeliveryEdgeProperty~
DeliveryRouteConsoleView --> DeliveryRouteResult
```

## Alignment Rule

Any implementation changes that affect class names, relationships, or public contracts must be reflected in this diagram immediately.
