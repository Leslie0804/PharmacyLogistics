using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Pedido de medicamentos de un cliente. Sus renglones se guardan en una secuencia enlazada propia
    /// (memoria dinámica), por lo que un pedido puede tener cualquier número de renglones.
    /// </summary>
    public sealed class Order
    {
        private readonly LinkedSequence<OrderLine> lines = new();

        public required string Id
        {
            get;
            init => field = DomainValidationException.RequireText(value, "identificador del pedido");
        }

        public required Customer Customer
        {
            get;
            init => field = DomainValidationException.RequireNotNull(value, "cliente del pedido");
        }

        public required ServiceLevel ServiceLevel
        {
            get;
            init => field = DomainValidationException.RequireDefined(value, "nivel de servicio del pedido");
        }

        /// <summary>Orden de llegada; desempata pedidos de igual prioridad (el menor sale primero).</summary>
        public required long ArrivalSequence
        {
            get;
            init => field = DomainValidationException.RequirePositive(value, "orden de llegada del pedido");
        }

        public int LineCount => lines.Count;

        public DistributionNode Destination => Customer.DeliveryNode;

        /// <summary>Peso total de los renglones. Tiempo O(r), espacio O(r), r = renglones.</summary>
        public double TotalWeightKg
        {
            get
            {
                double total = 0;
                foreach (OrderLine line in lines.ToArray())
                {
                    total += line.WeightKg;
                }

                return total;
            }
        }

        /// <summary>Indica si algún renglón exige cadena de frío. Tiempo O(r), espacio O(1).</summary>
        public bool RequiresColdChain => ContainsStorageType(StorageType.Refrigerated);

        /// <summary>
        /// Prioridad calculada: Express si el cliente contrató Express; si no, Controlado si contiene algún
        /// controlado; si no, Refrigerado si contiene algún refrigerado; si no, Estándar. Tiempo O(r), espacio O(1).
        /// </summary>
        public DispatchPriority DispatchPriority
        {
            get
            {
                if (ServiceLevel == ServiceLevel.Express)
                {
                    return DispatchPriority.Express;
                }

                if (ContainsStorageType(StorageType.Controlled))
                {
                    return DispatchPriority.Controlled;
                }

                return RequiresColdChain ? DispatchPriority.Refrigerated : DispatchPriority.Standard;
            }
        }

        /// <summary>Agrega un renglón al pedido. Tiempo O(1), espacio O(1).</summary>
        public void AddLine(OrderLine line)
        {
            lines.Add(DomainValidationException.RequireNotNull(line, "renglón del pedido"));
        }

        /// <summary>Copia de los renglones en orden de captura. Tiempo O(r), espacio O(r).</summary>
        public OrderLine[] GetLines() => lines.ToArray();

        private bool ContainsStorageType(StorageType storageType)
        {
            return lines.TryFind(line => line.StorageType == storageType, out _);
        }
    }
}
