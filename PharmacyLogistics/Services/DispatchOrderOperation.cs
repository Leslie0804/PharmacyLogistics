namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Despacho de un pedido en un vehículo. Deshacer: descargar el vehículo y devolver el pedido a la cola.
    /// </summary>
    internal sealed class DispatchOrderOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly DispatchRecord record;

        public DispatchOrderOperation(DispatchService service, DispatchRecord record)
        {
            this.service = service;
            this.record = record;
        }

        public string Description => $"Despacho del pedido {record.Order.Id} en el vehículo {record.Vehicle.Plate}";

        public void Undo() => service.ReturnToQueue(record);
    }
}
