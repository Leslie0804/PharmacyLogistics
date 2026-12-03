namespace PharmacyLogistics.Domain
{
    /// <summary>Tramo vial no dirigido entre dos nodos de la red, con su distancia en kilómetros.</summary>
    public sealed class RoadEdge
    {
        public RoadEdge(DistributionNode from, DistributionNode to, double distanceKm)
        {
            From = DomainValidationException.RequireNotNull(from, "nodo de origen del tramo");
            To = DomainValidationException.RequireNotNull(to, "nodo de destino del tramo");
            if (from.Id == to.Id)
            {
                throw new DomainValidationException("tramo vial", $"no puede unir el nodo {from.Id} consigo mismo");
            }

            DistanceKm = DomainValidationException.RequirePositive(distanceKm, "distancia del tramo");
        }

        public DistributionNode From { get; }

        public DistributionNode To { get; }

        public double DistanceKm { get; }
    }
}
