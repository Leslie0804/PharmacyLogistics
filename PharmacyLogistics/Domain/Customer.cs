namespace PharmacyLogistics.Domain
{
    /// <summary>Cliente de la farmacia; recibe sus pedidos en un domicilio de la red.</summary>
    public sealed class Customer
    {
        public Customer(string id, string name, DistributionNode deliveryNode)
        {
            Id = DomainValidationException.RequireText(id, "identificador del cliente");
            Name = DomainValidationException.RequireText(name, "nombre del cliente");
            DeliveryNode = DomainValidationException.RequireNotNull(deliveryNode, "domicilio del cliente");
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
