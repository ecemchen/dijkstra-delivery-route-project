namespace DataStructureLibrary.Graph;

public abstract class BasicEdgeProperty<TVertex>
{
    public uint Id { get; set; }
    public TVertex? Source { get; set; }
    public TVertex? Target { get; set; }
}
