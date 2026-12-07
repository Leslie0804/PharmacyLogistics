using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Registro de un pedido en el buffer de recepción. Deshacer: retirarlo del buffer.</summary>
    internal sealed class RegisterOrderOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly Order order;

        /// <summary>Recuerda el pedido registrado para poder retirarlo del buffer.</summary>
        public RegisterOrderOperation(DispatchService service, Order order)
        {
            this.service = service;
            this.order = order;
        }

        /// <inheritdoc />
        public string Description => $"Registro del pedido {order.Id} ({FormatServiceLevel(order.ServiceLevel)})";

        /// <inheritdoc />
        public void Undo() => service.WithdrawReceived(order);

        private static string FormatServiceLevel(ServiceLevel serviceLevel)
        {
            return serviceLevel == ServiceLevel.Express ? "Express" : "Estándar";
        }
    }
}
