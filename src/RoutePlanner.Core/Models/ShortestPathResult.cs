using DataStructureLibrary.Graph;

namespace RoutePlanner.Core.Models;

public class ShortestPathResult<TVertexProperty> where TVertexProperty : BasicVertexProperty, new()
{
    public ShortestPathResult(
        IReadOnlyDictionary<Vertex<TVertexProperty>, int> distances,
        IReadOnlyDictionary<Vertex<TVertexProperty>, Vertex<TVertexProperty>?> previous)
    {
        Distances = distances;
        Previous = previous;
    }

    public IReadOnlyDictionary<Vertex<TVertexProperty>, int> Distances { get; }
    public IReadOnlyDictionary<Vertex<TVertexProperty>, Vertex<TVertexProperty>?> Previous { get; }
}
