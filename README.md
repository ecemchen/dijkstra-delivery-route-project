# Dijkstra Delivery Route Project (.NET 10)

This project implements a delivery-route use case of Dijkstra's shortest path algorithm in C# using a clean modular class-library architecture.

## Repository

- GitHub: https://github.com/ecemchen/dijkstra-delivery-route-project
- GitHub Pages (target): https://ecemchen.github.io/dijkstra-delivery-route-project/

## Project Structure

```text
src/
  DataStructureLibrary/   # Generic graph data structures
  RoutePlanner.Core/      # Domain, algorithm contracts, Dijkstra, services
  RoutePlanner.App/       # Console application entry and presentation
tests/
  RoutePlanner.Tests/     # xUnit tests
docs/
  class-diagram.md
  class-diagram.puml
  assets/class-diagram.png
  index.md                # GitHub Pages content
```

## Requirements Coverage

1. Proper file management with folders/class libraries: implemented with `src` and `tests` projects.
2. Includes report/readme/source: `Report.md`, this `README.md`, and source files are included.
3. Uses benchmark-style graph library from CRC_CSD-19: generic `Graph`, `Vertex`, `Edge`, and base property architecture are used.
4. Inheritance, polymorphism, generics:
   - Inheritance: `DeliveryVertexProperty`, `DeliveryEdgeProperty`
   - Polymorphism: `IShortestPathAlgorithm` -> `DijkstraShortestPathAlgorithm`
   - Generics: graph and algorithm abstractions are generic
5. No external algorithm library: Dijkstra implemented manually.
6. GitHub Pages presentation: content prepared in `docs/index.md` and target link provided above.

## Build and Run

From repository root:

```bash
dotnet test dijkstra-delivery-route-project.slnx
dotnet run --project src/RoutePlanner.App/RoutePlanner.App.csproj
```

Expected route output:

- Route: `Warehouse -> HubB -> HubA -> Customer`
- Total cost: `8`

## Architecture and Diagram

- Mermaid source: `docs/class-diagram.md`
- PlantUML source: `docs/class-diagram.puml`
- PNG export: `docs/assets/class-diagram.png`

## Notes

- The current scenario graph is intentionally **directed**. Reverse routes must be added explicitly.
- Edge weight for routing is `TravelCost = DistanceKm + TrafficPenalty`.
