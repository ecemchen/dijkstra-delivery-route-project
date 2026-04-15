# Dijkstra Delivery Route Planner

This page presents the final project use case for Dijkstra's shortest path algorithm in C# (.NET 10).

## Use Case

The application models delivery locations as vertices and roads as weighted edges.  
It computes the shortest route from a source location (Warehouse) to a destination (Customer).

## Key Features

- Generic graph infrastructure (`Graph`, `Vertex`, `Edge`)
- Handwritten Dijkstra implementation (no external algorithm package)
- Modular architecture with class libraries
- Unit-tested shortest-path behavior

## Class Diagram

![Class Diagram](assets/class-diagram.png)

- Mermaid source: `docs/class-diagram.md`
- PlantUML source: `docs/class-diagram.puml`

## Example Output

- Route: `Warehouse -> HubB -> HubA -> Customer`
- Total cost: `8`

## Repository

- https://github.com/ecemchen/dijkstra-delivery-route-project
