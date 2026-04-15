using DataStructureLibrary.Graph;

namespace RoutePlanner.Core.Domain;

public class DeliveryVertexProperty : BasicVertexProperty
{
    public string ZoneCode { get; set; } = "UnknownZone";
}
