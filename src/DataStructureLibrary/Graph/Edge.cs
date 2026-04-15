namespace DataStructureLibrary.Graph;

public class Edge<TVertex, TEdgeProperty>
    where TEdgeProperty : BasicEdgeProperty<TVertex>, new()
{
    private static uint _idCounter;

    public Edge(TVertex source, TVertex target)
    {
        Property = new TEdgeProperty
        {
            Id = _idCounter++,
            Source = source,
            Target = target
        };
    }

    public TEdgeProperty Property { get; }

    public override string ToString()
    {
        return $"E({Property.Id}): ({Property.Source}) --> ({Property.Target})";
    }
}
