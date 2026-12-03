namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Paquete físico que se envía para surtir un pedido. Peso, urgencia y cadena de frío se fijan al
    /// crearlo, a partir del contenido del pedido en ese momento.
    /// </summary>
    public sealed class Package
    {
        public Package(string trackingNumber, Order order)
        {
            TrackingNumber = DomainValidationException.RequireText(trackingNumber, "número de guía");
            Order = DomainValidationException.RequireNotNull(order, "pedido del paquete");
            if (order.LineCount == 0)
            {
                throw new DomainValidationException($"paquete {TrackingNumber}", "el pedido no tiene medicamentos");
            }

            WeightKg = order.TotalWeightKg;
            Urgency = order.DispatchPriority;
            RequiresColdChain = order.RequiresColdChain;
        }

        public string TrackingNumber { get; }

        public Order Order { get; }

        public double WeightKg { get; }

        /// <summary>Urgencia del paquete: la prioridad de despacho de su pedido.</summary>
        public DispatchPriority Urgency { get; }

        public bool RequiresColdChain { get; }

        public DistributionNode Destination => Order.Destination;

        public string PostalCode => Destination.PostalCode;
    }
}
