using DataStructureLibrary.Graph;
using RoutePlanner.Core.Models;

namespace RoutePlanner.Core.Algorithms;

public class DijkstraShortestPathAlgorithm<TVertexProperty, TEdgeProperty>
    : IShortestPathAlgorithm<TVertexProperty, TEdgeProperty>
    where TVertexProperty : BasicVertexProperty, new()
    where TEdgeProperty : BasicEdgeProperty<Vertex<TVertexProperty>>, new()
{
    public ShortestPathResult<TVertexProperty> ComputeShortestPaths(
        Graph<TVertexProperty, TEdgeProperty> graph,
        Vertex<TVertexProperty> source,
        Func<TEdgeProperty, int> edgeCostSelector)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(edgeCostSelector);

        Dictionary<Vertex<TVertexProperty>, int> distances = new();
        Dictionary<Vertex<TVertexProperty>, Vertex<TVertexProperty>?> previous = new();
        PriorityQueue<Vertex<TVertexProperty>, int> queue = new();

        foreach (Vertex<TVertexProperty> vertex in graph.GetVertices())
        {
            distances[vertex] = int.MaxValue;
            previous[vertex] = null;
        }

        distances[source] = 0;
        queue.Enqueue(source, 0);

        while (queue.Count > 0)
        {
            Vertex<TVertexProperty> current = queue.Dequeue();
            int currentDistance = distances[current];
            if (currentDistance == int.MaxValue)
            {
                continue;
            }

            foreach (Edge<Vertex<TVertexProperty>, TEdgeProperty> edge in graph.GetEdges())
            {
                if (!ReferenceEquals(edge.Property.Source, current) || edge.Property.Target is null)
                {
                    continue;
                }

                Vertex<TVertexProperty> neighbor = edge.Property.Target;
                int cost = edgeCostSelector(edge.Property);

                if (cost < 0)
                {
                    throw new InvalidOperationException("Dijkstra requires non-negative edge weights.");
                }

                int candidateDistance = currentDistance + cost;
                if (candidateDistance < distances[neighbor])
                {
                    distances[neighbor] = candidateDistance;
                    previous[neighbor] = current;
                    queue.Enqueue(neighbor, candidateDistance);
                }
            }
        }

        return new ShortestPathResult<TVertexProperty>(distances, previous);
    }

    public IReadOnlyList<Vertex<TVertexProperty>> ReconstructPath(
        ShortestPathResult<TVertexProperty> result,
        Vertex<TVertexProperty> target)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(target);

        if (!result.Distances.TryGetValue(target, out int targetDistance) || targetDistance == int.MaxValue)
        {
            return [];
        }

        List<Vertex<TVertexProperty>> path = [];
        Vertex<TVertexProperty>? current = target;
        while (current is not null)
        {
            path.Add(current);
            current = result.Previous[current];
        }

        path.Reverse();
        return path;
    }
}
