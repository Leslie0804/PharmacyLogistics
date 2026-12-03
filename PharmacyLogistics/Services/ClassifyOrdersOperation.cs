using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Clasificación: los pedidos del buffer pasaron a la cola de prioridad. Deshacer: devolverlos al buffer
    /// en su orden original de llegada (solo si caben todos).
    /// </summary>
    internal sealed class ClassifyOrdersOperation : IReversibleOperation
    {
        private readonly DispatchService service;
        private readonly Order[] classifiedOrders;

        public ClassifyOrdersOperation(DispatchService service, Order[] classifiedOrders)
        {
            this.service = service;
            this.classifiedOrders = classifiedOrders;
        }

        public string Description => $"Clasificación de {classifiedOrders.Length} pedido(s) recibido(s)";

        public void Undo() => service.ReturnToReception(classifiedOrders);
    }
}
