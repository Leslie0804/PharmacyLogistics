using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera la red logística de ejemplo: 1 almacén central, 4 distribuidoras y 12 domicilios,
    /// conexa por construcción y con distancias en kilómetros.
    /// </summary>
    /// <remarks>
    /// Posiciones en el arreglo de nodos: 0 = almacén, 1..4 = distribuidoras, 5..16 = domicilios.
    /// La conexidad está garantizada porque el almacén se une a todas las distribuidoras y cada domicilio
    /// se une a su distribuidora más cercana (eso ya forma un árbol que toca todos los nodos).
    /// </remarks>
    public sealed class LogisticsNetworkGenerator
    {
        public const int CollectionCenterCount = 4;
        public const int DeliveryAddressCount = 12;
        public const int NodeCount = 1 + CollectionCenterCount + DeliveryAddressCount;
        private const int FirstAddressIndex = 1 + CollectionCenterCount;
        private const double CenterX = 500;
        private const double CenterY = 350;
        private const double KilometersPerMapUnit = 0.04;
        private const int BasePostalCode = 58000;

        private readonly Random random;

        /// <summary>Crea el generador con la fuente aleatoria del escenario (semilla fija). Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public LogisticsNetworkGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador de la red necesita una fuente de números aleatorios.");
        }

        /// <summary>Crea los 17 nodos de la red. Tiempo O(V), espacio O(V).</summary>
        public DistributionNode[] CreateNodes()
        {
            var nodes = new DistributionNode[NodeCount];
            nodes[0] = CreateWarehouse();
            for (int center = 1; center <= CollectionCenterCount; center++)
            {
                nodes[center] = CreateCollectionCenter(center);
            }

            for (int address = 0; address < DeliveryAddressCount; address++)
            {
                nodes[FirstAddressIndex + address] = CreateDeliveryAddress(address + 1, nodes);
            }

            return nodes;
        }

        /// <summary>
        /// Crea los tramos viales: almacén–distribuidoras, anillo de distribuidoras, cada domicilio con su distribuidora más
        /// cercano y con su domicilio vecino más cercano. Tiempo O(V²), espacio O(V²) por la matriz de control.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los nodos son nulos.</exception>
        public RoadEdge[] CreateEdges(DistributionNode[] nodes)
        {
            var network = new RoadNetwork(nodes ?? throw new ArgumentNullException(
                nameof(nodes), "Se necesitan los nodos para crear los tramos."));
            for (int center = 1; center <= CollectionCenterCount; center++)
            {
                network.Connect(0, center);
                network.Connect(center, center % CollectionCenterCount + 1);
            }

            for (int address = FirstAddressIndex; address < NodeCount; address++)
            {
                network.Connect(address, network.FindNearest(address, 1, FirstAddressIndex));
                network.Connect(address, network.FindNearest(address, FirstAddressIndex, NodeCount));
            }

            return network.ToArray();
        }

        private static DistributionNode CreateWarehouse()
        {
            return new DistributionNode
            {
                Id = "ALM-00",
                Name = "Almacén central",
                NodeType = NodeType.CentralWarehouse,
                PostalCode = FormatPostalCode(BasePostalCode),
                X = CenterX,
                Y = CenterY
            };
        }

        private DistributionNode CreateCollectionCenter(int center)
        {
            // Las distribuidoras se reparten en círculo alrededor del almacén, con una pequeña variación aleatoria.
            double angle = 2 * Math.PI * (center - 1) / CollectionCenterCount + Jitter(0.15);
            double radius = 220 + random.NextDouble() * 80;
            return new DistributionNode
            {
                Id = $"DIS-{center:00}",
                Name = $"Distribuidora {center}",
                NodeType = NodeType.CollectionCenter,
                PostalCode = FormatPostalCode(BasePostalCode + center * 100),
                X = Math.Round(CenterX + radius * Math.Cos(angle), 1),
                Y = Math.Round(CenterY + radius * Math.Sin(angle), 1)
            };
        }

        private DistributionNode CreateDeliveryAddress(int number, DistributionNode[] nodes)
        {
            // Cada domicilio se ubica cerca de una distribuidora elegida al azar; su código postal es de esa zona.
            int center = random.Next(1, CollectionCenterCount + 1);
            double angle = random.NextDouble() * 2 * Math.PI;
            double distance = 20 + random.NextDouble() * 90;
            return new DistributionNode
            {
                Id = $"DOM-{number:00}",
                Name = $"Domicilio {number:00}",
                NodeType = NodeType.DeliveryAddress,
                PostalCode = FormatPostalCode(BasePostalCode + center * 100 + random.Next(1, 100)),
                X = Math.Round(nodes[center].X + distance * Math.Cos(angle), 1),
                Y = Math.Round(nodes[center].Y + distance * Math.Sin(angle), 1)
            };
        }

        private static string FormatPostalCode(int postalCode) => postalCode.ToString("00000");

        private double Jitter(double amplitude) => (random.NextDouble() * 2 - 1) * amplitude;

        /// <summary>Acumula tramos sin repetir pares de nodos.</summary>
        private sealed class RoadNetwork
        {
            private readonly DistributionNode[] nodes;
            private readonly bool[,] connected;
            private readonly LinkedSequence<RoadEdge> edges = new();

            public RoadNetwork(DistributionNode[] nodes)
            {
                this.nodes = nodes;
                connected = new bool[nodes.Length, nodes.Length];
            }

            public void Connect(int first, int second)
            {
                if (first == second || connected[first, second])
                {
                    return;
                }

                connected[first, second] = true;
                connected[second, first] = true;
                edges.Add(new RoadEdge(nodes[first], nodes[second], DistanceKm(first, second)));
            }

            // Busca, entre las posiciones [start, end), el nodo más cercano distinto de "origin".
            public int FindNearest(int origin, int start, int end)
            {
                int nearest = -1;
                for (int candidate = start; candidate < end; candidate++)
                {
                    bool isCloser = nearest < 0 || DistanceKm(origin, candidate) < DistanceKm(origin, nearest);
                    if (candidate != origin && isCloser)
                    {
                        nearest = candidate;
                    }
                }

                return nearest;
            }

            public RoadEdge[] ToArray() => edges.ToArray();

            private double DistanceKm(int first, int second)
            {
                double deltaX = nodes[first].X - nodes[second].X;
                double deltaY = nodes[first].Y - nodes[second].Y;
                double kilometers = Math.Sqrt(deltaX * deltaX + deltaY * deltaY) * KilometersPerMapUnit;
                return Math.Max(0.1, Math.Round(kilometers, 1));
            }
        }
    }
}
