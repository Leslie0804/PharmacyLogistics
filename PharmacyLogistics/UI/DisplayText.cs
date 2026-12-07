using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.UI
{
    /// <summary>Textos en español que la interfaz muestra para los valores del dominio y de los algoritmos.</summary>
    internal static class DisplayText
    {
        /// <summary>Nombre de la prioridad de despacho (RN-08). Tiempo O(1).</summary>
        public static string Describe(DispatchPriority priority) => priority switch
        {
            DispatchPriority.Express => "Express",
            DispatchPriority.Controlled => "Controlado",
            DispatchPriority.Refrigerated => "Refrigerado",
            _ => "Estándar"
        };

        /// <summary>Nombre del tipo de almacenamiento. Tiempo O(1).</summary>
        public static string Describe(StorageType storageType) => storageType switch
        {
            StorageType.Refrigerated => "Refrigerado",
            StorageType.Controlled => "Controlado",
            _ => "Ambiente"
        };

        /// <summary>Nombre del nivel de servicio contratado. Tiempo O(1).</summary>
        public static string Describe(ServiceLevel serviceLevel) =>
            serviceLevel == ServiceLevel.Express ? "Express" : "Estándar";

        /// <summary>Frase con la etapa del envío y, si ya salió, el vehículo. Tiempo O(1).</summary>
        public static string Describe(ShipmentReport report)
        {
            if (report.TryGetVehicle(out Vehicle? vehicle))
            {
                return $"despachado en el vehículo {vehicle.Plate}";
            }

            return report.Status == ShipmentStatus.InReception
                ? "en recepción (falta clasificarlo)"
                : "en la cola de despacho";
        }

        /// <summary>Nombre del tipo de nodo de la red. Tiempo O(1).</summary>
        public static string Describe(NodeType nodeType) => nodeType switch
        {
            NodeType.CentralWarehouse => "Almacén central",
            NodeType.CollectionCenter => "Centro de acopio",
            _ => "Domicilio"
        };

        /// <summary>Nombre corto de la acción de un paso de la traza de Dijkstra. Tiempo O(1).</summary>
        public static string Describe(ShortestPathTraceAction action) => action switch
        {
            ShortestPathTraceAction.Settle => "Extraer y fijar",
            ShortestPathTraceAction.Improve => "Mejora",
            ShortestPathTraceAction.KeepCurrent => "No mejora",
            ShortestPathTraceAction.SkipSettled => "Vecino ya fijo",
            _ => "Descartar vieja"
        };

        /// <summary>Kilómetros con un decimal; "∞" si aún no se alcanza y "—" si no aplica (NaN).</summary>
        public static string FormatKm(double kilometers)
        {
            if (double.IsNaN(kilometers))
            {
                return "—";
            }

            return double.IsPositiveInfinity(kilometers) ? "∞" : kilometers.ToString("0.0");
        }

        /// <summary>Identificador y nombre del nodo. Tiempo O(1).</summary>
        public static string Describe(DistributionNode node) => $"{node.Id} — {node.Name}";

        /// <summary>Extremos y distancia del tramo. Tiempo O(1).</summary>
        public static string Describe(RoadEdge road) => $"{road.From.Id} – {road.To.Id} ({road.DistanceKm:0.0} km)";

        /// <summary>Nombre del criterio de ordenamiento de paquetes. Tiempo O(1).</summary>
        public static string Describe(PackageSortCriterion criterion) => criterion switch
        {
            PackageSortCriterion.Weight => "Peso (ligero → pesado)",
            PackageSortCriterion.PostalCode => "Código postal",
            _ => "Urgencia (Express → Estándar)"
        };

        /// <summary>Nombre del tipo de datos del benchmark de ordenamiento. Tiempo O(1).</summary>
        public static string Describe(SortDataKind dataKind) => dataKind switch
        {
            SortDataKind.Sorted => "Ordenado",
            SortDataKind.Reversed => "Inverso",
            _ => "Aleatorio"
        };

        /// <summary>Nombre de la estructura del benchmark de búsqueda. Tiempo O(1).</summary>
        public static string Describe(SearchStructureKind structure) => structure switch
        {
            SearchStructureKind.HashTable => "Tabla hash",
            SearchStructureKind.BinarySearchTree => "ABB",
            _ => "Secuencial"
        };
    }
}
