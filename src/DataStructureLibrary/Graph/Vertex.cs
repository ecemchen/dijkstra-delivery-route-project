namespace DataStructureLibrary.Graph;

public class Vertex<TVertexProperty> where TVertexProperty : BasicVertexProperty, new()
{
    private static uint _idCounter;

    public Vertex(string name)
    {
        Property = new TVertexProperty
        {
            Id = _idCounter++,
            Name = name
        };
    }

    public TVertexProperty Property { get; }

    public override string ToString()
    {
        return $"V({Property.Id}) = {Property.Name}";
    }
}
