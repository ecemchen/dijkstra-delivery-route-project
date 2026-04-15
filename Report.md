# Report

Course: C# Development SS2026 

Student ID: [cc221049]

BCC Group: [B]

Name: [Ecem TASALI]

## 1. Project Goal

The goal is to implement a use case of Dijkstra's algorithm using C# (.NET 10): a delivery route planner that computes the shortest route between locations on a weighted graph.

## 2. Technical Stack

- Language: C#
- Runtime: .NET 10 (`net10.0`)
- Test Framework: xUnit
- Diagram formats: PlantUML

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

## Methodology

The project was developed in layered milestones:

1. Defined class-library architecture and class diagram first.
2. Implemented a generic graph foundation (`DataStructureLibrary`).
3. Implemented domain-specialized route models and Dijkstra logic in `RoutePlanner.Core`.
4. Built a console presentation layer in `RoutePlanner.App`.
5. Added xUnit tests and documentation assets.

This sequence ensured design-first development and traceability between diagram and implementation.

## 5. Algorithm Design

The implementation follows standard Dijkstra steps for non-negative edge weights:

1. Initialize all distances to infinity, source to zero.
2. Use a priority queue to always process the current minimum-distance node.
3. Relax outgoing edges and update distances/predecessors when a better path is found.
4. Reconstruct path using the predecessor map.

## 6. Complexity

- Time complexity: approximately `O((V + E) log V)` with a priority queue.
- Space complexity: `O(V)` for distance and predecessor maps (excluding graph storage).

## Additional Features

- PlantUML version of the class diagram is included.
- A PNG diagram export is included for presentation/report usage.
- Requirement-to-implementation mapping is explicitly documented in README and this report.


## 7. Diagram Assets

- `docs/class-diagram.md` (Mermaid source)
- `docs/class-diagram.puml` (PlantUML source)
- `docs/assets/class-diagram.png` (rendered diagram for presentation)

## Discussion/Conclusion

The main challenge was balancing beginner-friendly clarity with clean OOP architecture.  
This was solved by using one-class-per-file organization and explicit abstractions (`IShortestPathAlgorithm`) while preserving simple scenario setup and output.

The project currently uses a directed graph sample for clarity and can be extended with undirected helpers and additional route datasets.

## Work with
 
Implementation and submission artifacts in this project are prepared as individual work.

## Reference

- Dijkstra algorithm overview: https://en.wikipedia.org/wiki/Dijkstra%27s_algorithm

