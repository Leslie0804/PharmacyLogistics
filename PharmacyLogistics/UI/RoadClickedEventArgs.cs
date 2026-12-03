using PharmacyLogistics.Domain;

namespace PharmacyLogistics.UI
{
    /// <summary>Datos del clic sobre un tramo del mapa.</summary>
    public sealed class RoadClickedEventArgs : EventArgs
    {
        public RoadClickedEventArgs(RoadEdge road)
        {
            Road = road;
        }

        public RoadEdge Road { get; }
    }
}
