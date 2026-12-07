namespace PharmacyLogistics.Domain
{
    /// <summary>Función de un nodo dentro de la red logística.</summary>
    /// <remarks>En la interfaz, <see cref="CollectionCenter"/> se muestra como "Distribuidora".</remarks>
    public enum NodeType
    {
        CentralWarehouse,
        CollectionCenter,
        DeliveryAddress
    }
}
