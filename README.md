# Dijkstra Delivery Route Project (.NET 10)

## About The Project

This project implements a delivery-route use case of Dijkstra's shortest path algorithm in C# using a clean modular class-library architecture.

Built with:

- C#
- .NET 10 (`net10.0`)
- xUnit for tests
- PlantUML for class diagram documentation

## Project Structure

```text
src/
  DataStructureLibrary/   # Generic graph data structures
  RoutePlanner.Core/      # Domain, algorithm contracts, Dijkstra, services
  RoutePlanner.App/       # Console application entry and presentation
tests/
  RoutePlanner.Tests/     # xUnit tests
docs/
  class-diagram.puml
  assets/class-diagram.png
  index.md                # GitHub Pages content
```

## Requirements 

1. Proper file management with folders/class libraries: implemented with `src` and `tests` projects.
2. Includes report/readme/source: `Report.md`, this `README.md`, and source files are included.
3. Uses DataStructureLibrary/Graph developed in the lectures. Also, generic `Graph`, `Vertex`, `Edge`, and base property architecture are used.
4. Inheritance, polymorphism, generics:
   - Inheritance: `DeliveryVertexProperty`, `DeliveryEdgeProperty`
   - Polymorphism: `IShortestPathAlgorithm` -> `DijkstraShortestPathAlgorithm`
   - Generics: graph and algorithm abstractions are generic
5. No external algorithm library: Dijkstra implemented manually.
6. GitHub Pages presentation: content prepared in `docs/index.md` and target link provided above.

## Getting Started

### Prerequisites

- .NET SDK 10.0+

### Installation

Open terminal in project root and run restore/build/test.

### Usage

From repository root:

```bash
dotnet test dijkstra-delivery-route-project.slnx
dotnet run --project src/RoutePlanner.App/RoutePlanner.App.csproj
```

Expected route output:

- Route: `Warehouse -> HubB -> HubA -> Customer`
- Total cost: `8`

## Build and Run

```bash
dotnet build dijkstra-delivery-route-project.slnx
dotnet test dijkstra-delivery-route-project.slnx
dotnet run --project src/RoutePlanner.App/RoutePlanner.App.csproj
```

## Architecture and Diagram

- PlantUML source: `docs/class-diagram.puml`
- PNG export: `docs/assets/class-diagram.png`

## Notes

- The current scenario graph is intentionally **directed**. Reverse routes must be added explicitly.
- Edge weight for routing is `TravelCost = DistanceKm + TrafficPenalty`.

## Roadmap

- [x] Modular project structure with class libraries
- [x] Generic graph and handwritten Dijkstra implementation
- [x] Unit tests for shortest-path behavior
- [x] Class diagrams (Mermaid + PlantUML + PNG)
- [ ] Optional mode toggle for undirected graph behavior
- [ ] Additional scenarios for experimentation

## Contributing

This project is currently prepared as a course submission. Suggestions and feedback are welcome.

## License

For course submission use. Add a formal open-source license if public reuse is intended.


