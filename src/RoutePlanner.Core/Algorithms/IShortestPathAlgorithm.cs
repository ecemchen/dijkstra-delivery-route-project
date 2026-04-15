using DataStructureLibrary.Graph;
using RoutePlanner.Core.Models;

namespace RoutePlanner.Core.Algorithms;

public interface IShortestPathAlgorithm<TVertexProperty, TEdgeProperty>
    where TVertexProperty : BasicVertexProperty, new()
    where TEdgeProperty : BasicEdgeProperty<Vertex<TVertexProperty>>, new()
{
    ShortestPathResult<TVertexProperty> ComputeShortestPaths(
        Graph<TVertexProperty, TEdgeProperty> graph,
        Vertex<TVertexProperty> source,
        Func<TEdgeProperty, int> edgeCostSelector);
}
