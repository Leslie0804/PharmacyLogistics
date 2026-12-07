namespace PharmacyLogistics.Domain
{
    /// <summary>Cliente de la farmacia; recibe sus pedidos en un domicilio de la red.</summary>
    public sealed class Customer
    {
        /// <summary>Crea un cliente con su domicilio de entrega. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">
        /// Si falta un dato o el nodo no es un domicilio de entrega.
        /// </exception>
        public Customer(string id, string name, DistributionNode deliveryNode)
        {
            Id = DomainRules.RequireText(id, "identificador del cliente");
            Name = DomainRules.RequireText(name, "nombre del cliente");
            DeliveryNode = DomainRules.RequireNotNull(deliveryNode, "domicilio del cliente");
            if (deliveryNode.NodeType != NodeType.DeliveryAddress)
            {
                throw new DomainValidationException("domicilio del cliente", "debe ser un domicilio de entrega");
            }
        }

        public string Id { get; }

        public string Name { get; }

        public DistributionNode DeliveryNode { get; }

        public string PostalCode => DeliveryNode.PostalCode;
    }
}
