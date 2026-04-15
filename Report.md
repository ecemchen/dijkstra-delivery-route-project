# Report - Dijkstra Delivery Route Project

## 1. Project Goal

The goal is to implement a meaningful use case of Dijkstra's algorithm using C# (.NET 10): a delivery route planner that computes the shortest route between locations on a weighted graph.

## 2. Technical Stack

- Language: C#
- Runtime: .NET 10 (`net10.0`)
- Test Framework: xUnit
- Diagram formats: Mermaid and PlantUML

## 3. Architecture Overview

The solution is split into focused modules:

- `DataStructureLibrary`: reusable generic graph infrastructure.
- `RoutePlanner.Core`: domain models, algorithm abstractions, Dijkstra implementation, and route service.
- `RoutePlanner.App`: console app that constructs a scenario and presents results.
- `RoutePlanner.Tests`: correctness tests for shortest path behavior.

This separation enforces clean responsibilities and keeps algorithm logic independent from UI concerns.

## 4. OOP Principles Used

### 4.1 Inheritance

- `DeliveryVertexProperty` inherits from `BasicVertexProperty`.
- `DeliveryEdgeProperty` inherits from `BasicEdgeProperty<Vertex<DeliveryVertexProperty>>`.

Inheritance allows domain-specific route information to extend generic graph properties.

### 4.2 Polymorphism

- `IShortestPathAlgorithm<TVertexProperty, TEdgeProperty>` defines a contract.
- `DijkstraShortestPathAlgorithm<TVertexProperty, TEdgeProperty>` provides a concrete implementation.

Application code can depend on the interface, enabling future algorithm substitution without changing consumers.

### 4.3 Generics

- `Graph<TVertexProperty, TEdgeProperty>`
- `Vertex<TVertexProperty>`
- `Edge<TVertex, TEdgeProperty>`
- `IShortestPathAlgorithm<TVertexProperty, TEdgeProperty>`

Generics make the graph and algorithm reusable for multiple domains beyond delivery routing.

### 4.4 Single Responsibility Principle (SRP)

- Graph data structure responsibilities are separated from shortest-path computation.
- Scenario building and output formatting are separated from core logic.
- Tests are isolated in a dedicated project.

## 5. Algorithm Design

The implementation follows standard Dijkstra steps for non-negative edge weights:

1. Initialize all distances to infinity, source to zero.
2. Use a priority queue to always process the current minimum-distance node.
3. Relax outgoing edges and update distances/predecessors when a better path is found.
4. Reconstruct path using the predecessor map.

## 6. Complexity

- Time complexity: approximately `O((V + E) log V)` with a priority queue.
- Space complexity: `O(V)` for distance and predecessor maps (excluding graph storage).

## 7. Requirement-by-Requirement Verification

1. Proper file management using folders and class libraries: fulfilled.
2. `Report.md`, `README.md`, and source files included: fulfilled.
3. Usage of DataStructureLibrary/Graph developed in sample code (CRC_CSD-19): fulfilled via aligned generic graph architecture (`Graph`, `Vertex`, `Edge`, base property pattern).
4. Usage of Inheritance, Polymorphism, Generics: fulfilled and demonstrated in code.
5. No external algorithm libraries: fulfilled (algorithm implemented manually).
6. GitHub Pages presentation with link: docs prepared under `docs/` and target link included.

## 8. GitHub and Pages

- Repository: https://github.com/ecemchen/dijkstra-delivery-route-project
- GitHub Pages target: https://ecemchen.github.io/dijkstra-delivery-route-project/

## 9. Diagram Assets

- `docs/class-diagram.md` (Mermaid source)
- `docs/class-diagram.puml` (PlantUML source)
- `docs/assets/class-diagram.png` (rendered diagram for presentation)
