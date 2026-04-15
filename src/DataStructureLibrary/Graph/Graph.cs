namespace DataStructureLibrary.Graph;

public class Graph<TVertexProperty, TEdgeProperty>
    where TVertexProperty : BasicVertexProperty, new()
    where TEdgeProperty : BasicEdgeProperty<Vertex<TVertexProperty>>, new()
{
    private readonly LinkedList<Vertex<TVertexProperty>> _vertices = new();
    private readonly LinkedList<Edge<Vertex<TVertexProperty>, TEdgeProperty>> _edges = new();

    public Vertex<TVertexProperty> AddVertex(string name)
    {
        Vertex<TVertexProperty>? existingVertex = HasVertex(name);
        if (existingVertex is not null)
        {
            return existingVertex;
        }

        Vertex<TVertexProperty> newVertex = new(name);
        _vertices.AddLast(newVertex);
        return newVertex;
    }

    public void RemoveVertex(string name)
    {
        Vertex<TVertexProperty>? vertex = HasVertex(name);
        if (vertex is null)
        {
            return;
        }

        _edges.RemoveAll(e => e.Property.Source == vertex || e.Property.Target == vertex);
        _vertices.Remove(vertex);
    }

    public Vertex<TVertexProperty>? HasVertex(string name)
    {
        foreach (Vertex<TVertexProperty> vertex in _vertices)
        {
            if (vertex.Property.Name == name)
            {
                return vertex;
            }
        }

        return null;
    }

    public Edge<Vertex<TVertexProperty>, TEdgeProperty>? AddEdge(
        Vertex<TVertexProperty>? source,
        Vertex<TVertexProperty>? target)
    {
        if (source is null || target is null)
        {
            return null;
        }

        Edge<Vertex<TVertexProperty>, TEdgeProperty>? existingEdge = HasEdge(source, target);
        if (existingEdge is not null)
        {
            return existingEdge;
        }

        Edge<Vertex<TVertexProperty>, TEdgeProperty> newEdge = new(source, target);
        _edges.AddLast(newEdge);
        return newEdge;
    }

    public void RemoveEdge(Vertex<TVertexProperty>? source, Vertex<TVertexProperty>? target)
    {
        Edge<Vertex<TVertexProperty>, TEdgeProperty>? edge = HasEdge(source, target);
        if (edge is not null)
        {
            _edges.Remove(edge);
        }
    }

    public Edge<Vertex<TVertexProperty>, TEdgeProperty>? HasEdge(
        Vertex<TVertexProperty>? source,
        Vertex<TVertexProperty>? target)
    {
        if (source is null || target is null)
        {
            return null;
        }

        foreach (Edge<Vertex<TVertexProperty>, TEdgeProperty> edge in _edges)
        {
            if (edge.Property.Source == source && edge.Property.Target == target)
            {
                return edge;
            }
        }

        return null;
    }

    public IEnumerable<Vertex<TVertexProperty>> GetVertices()
    {
        return _vertices;
    }

    public IEnumerable<Edge<Vertex<TVertexProperty>, TEdgeProperty>> GetEdges()
    {
        return _edges;
    }
}
