using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Resultado de planear una ruta: si existe, los nodos y la hoja de ruta; siempre, la traza de Dijkstra.
    /// Un destino inalcanzable es un resultado normal y explícito (<see cref="IsReachable"/> = false), no un error.
    /// </summary>
    public sealed class RoutePlan
    {
        private readonly DistributionNode[] nodes;
        private readonly RouteLeg[] legs;
        private readonly ShortestPathTraceStep<string>[] trace;

        private RoutePlan(DistributionNode[] nodes, RouteLeg[] legs, ShortestPathTraceStep<string>[] trace)
        {
            this.nodes = nodes;
            this.legs = legs;
            this.trace = trace;
        }

        public required DistributionNode Origin { get; init; }

        public required DistributionNode Destination { get; init; }

        public bool IsReachable => nodes.Length > 0;

        /// <summary>Distancia total en kilómetros. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="RouteException">Si el destino es inalcanzable.</exception>
        public double TotalKm
        {
            get
            {
                RequireReachable("consultar la distancia total");
                return legs.Length == 0 ? 0 : legs[^1].CumulativeKm;
            }
        }

        /// <summary>Tiempo total estimado en minutos ([SUPUESTO] de velocidad promedio). Tiempo O(1).</summary>
        /// <exception cref="RouteException">Si el destino es inalcanzable.</exception>
        public double EstimatedMinutes => RoutingService.ToMinutes(TotalKm);

        /// <summary>Ruta encontrada: el primer nodo es el origen y el último el destino.</summary>
        public static RoutePlan Reachable(
            DistributionNode[] nodes, RouteLeg[] legs, ShortestPathTraceStep<string>[] trace) =>
            new(nodes, legs, trace) { Origin = nodes[0], Destination = nodes[^1] };

        /// <summary>No existe ningún camino abierto entre el origen y el destino.</summary>
        public static RoutePlan Unreachable(
            DistributionNode origin, DistributionNode destination, ShortestPathTraceStep<string>[] trace) =>
            new([], [], trace) { Origin = origin, Destination = destination };

        /// <summary>Copia de los nodos de la ruta (vacía si es inalcanzable). Tiempo O(L), espacio O(L).</summary>
        public DistributionNode[] GetNodes() => (DistributionNode[])nodes.Clone();

        /// <summary>Copia de la hoja de ruta, un renglón por tramo. Tiempo O(L), espacio O(L).</summary>
        public RouteLeg[] GetLegs() => (RouteLeg[])legs.Clone();

        /// <summary>Copia de la traza de Dijkstra. Tiempo O(V + E), espacio O(V + E).</summary>
        public ShortestPathTraceStep<string>[] GetTrace() => (ShortestPathTraceStep<string>[])trace.Clone();

        private void RequireReachable(string operation)
        {
            if (!IsReachable)
            {
                throw new RouteException(operation,
                    $"no hay ruta disponible de {Origin.Id} a {Destination.Id} con los tramos abiertos");
            }
        }
    }
}
