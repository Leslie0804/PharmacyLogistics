namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Nodo de la red logística: almacén central, centro de acopio o domicilio de entrega.
    /// Las coordenadas X/Y ubican el nodo en el plano para dibujar la red.
    /// </summary>
    public sealed class DistributionNode
    {
        public required string Id
        {
            get;
            init => field = DomainValidationException.RequireText(value, "identificador del nodo");
        }

        public required string Name
        {
            get;
            init => field = DomainValidationException.RequireText(value, "nombre del nodo");
        }

        public required NodeType NodeType
        {
            get;
            init => field = DomainValidationException.RequireDefined(value, "tipo de nodo");
        }

        public required string PostalCode
        {
            get;
            init => field = DomainValidationException.RequirePostalCode(value, "código postal del nodo");
        }

        public required double X
        {
            get;
            init => field = DomainValidationException.RequireFinite(value, "coordenada X del nodo");
        }

        public required double Y
        {
            get;
            init => field = DomainValidationException.RequireFinite(value, "coordenada Y del nodo");
        }
    }
}
