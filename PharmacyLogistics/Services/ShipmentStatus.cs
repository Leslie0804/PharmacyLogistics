namespace PharmacyLogistics.Services
{
    /// <summary>Etapa en la que se encuentra un envío dentro del flujo de despacho.</summary>
    public enum ShipmentStatus
    {
        /// <summary>Registrado, en el buffer de recepción esperando clasificación.</summary>
        InReception = 0,

        /// <summary>En la cola de prioridad esperando vehículo.</summary>
        Pending = 1,

        /// <summary>Cargado en un vehículo.</summary>
        Dispatched = 2
    }
}
