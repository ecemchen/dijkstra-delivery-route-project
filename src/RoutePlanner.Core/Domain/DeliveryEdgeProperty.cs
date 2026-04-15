using DataStructureLibrary.Graph;

namespace RoutePlanner.Core.Domain;

public class DeliveryEdgeProperty : BasicEdgeProperty<Vertex<DeliveryVertexProperty>>
{
    public int DistanceKm { get; set; }
    public int TrafficPenalty { get; set; }
    public int TravelCost => DistanceKm + TrafficPenalty;
}
