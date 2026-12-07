using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Despacho priorizado con auditoría. Flujo: registrar pedido → buffer de recepción (FIFO) → clasificar →
    /// cola de prioridad (heap) → despachar al primer vehículo compatible. Cada operación se apila en la
    /// bitácora (pila) y puede revertirse en orden inverso (LIFO).
    /// </summary>
    /// <remarks>
    /// Invariante de la bitácora: al revertir una operación, todas las posteriores ya se revirtieron, así que el
    /// estado es exactamente el que dejó esa operación. Si una reversión falla, la operación sigue en la pila
    /// y el estado no cambia.
    /// </remarks>
    public sealed class DispatchService
    {
        private readonly IReceptionBuffer<Order> reception;
        private readonly IPriorityQueue<Order> pending;
        private readonly IStack<IReversibleOperation> auditLog = new LinkedStack<IReversibleOperation>();
        // Dos índices hash sobre los mismos paquetes: por guía (búsqueda de envíos, RF-10) y por pedido (despacho).
        private readonly IHashTable<string, Package> packagesByTracking =
            new ChainedHashTable<string, Package>(new PolynomialStringHash());
        private readonly IHashTable<string, Package> packagesByOrderId =
            new ChainedHashTable<string, Package>(new PolynomialStringHash());
        private readonly LinkedSequence<DispatchRecord> dispatched = new();
        private readonly Vehicle[] fleet;
        private int nextOrderNumber;
        private long nextArrivalSequence;
        private int nextTrackingNumber;

        /// <summary>Crea el servicio con un buffer dinámico (sin límite). Tiempo O(n + p), espacio O(n + p).</summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public DispatchService(SampleScenario scenario)
            : this(scenario, new DynamicReceptionBuffer<Order>())
        {
        }

        /// <summary>
        /// Crea el servicio con el buffer indicado. Los pedidos del escenario entran directo a la cola con el
        /// heapify de Floyd, en O(n); no pasan por el buffer ni se registran en la bitácora.
        /// Tiempo O(n + p), espacio O(n + p), n = pedidos, p = paquetes.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario o el buffer son nulos.</exception>
        public DispatchService(SampleScenario scenario, IReceptionBuffer<Order> receptionBuffer)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El servicio de despacho necesita un escenario.");
            }

            reception = receptionBuffer ?? throw new ArgumentNullException(
                nameof(receptionBuffer), "El servicio de despacho necesita un buffer de recepción.");
            pending = new BinaryHeapPriorityQueue<Order>(new OrderDispatchComparer(), scenario.Orders);
            fleet = scenario.Vehicles;
            AddPackages(scenario.Packages);
            ContinueNumberingAfter(scenario);
        }

        /// <summary>
        /// Crea el servicio con la cola de despacho vacía (así arranca el programa): solo toma la flota del
        /// escenario. Los pedidos del escenario no se cargan, pero la numeración de pedidos y guías continúa
        /// después de ellos para no repetir las guías que muestra la pestaña de Ordenamiento.
        /// Tiempo O(n + v), espacio O(v), n = pedidos del escenario, v = vehículos.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public static DispatchService CreateWithEmptyQueue(SampleScenario scenario)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El servicio de despacho necesita un escenario.");
            }

            var service = new DispatchService(WithoutOrders(scenario), new DynamicReceptionBuffer<Order>());
            service.ContinueNumberingAfter(scenario);
            return service;
        }

        public int ReceivedCount => reception.Count;

        public int PendingCount => pending.Count;

        public int DispatchedCount => dispatched.Count;

        public int AuditLogCount => auditLog.Count;

        /// <summary>
        /// Registra un pedido nuevo en el buffer de recepción y le asigna id, orden de llegada y guía.
        /// Tiempo O(r) (más O(1) del buffer), espacio O(r), r = renglones.
        /// </summary>
        /// <exception cref="DispatchException">Si el borrador no tiene renglones o el buffer está lleno.</exception>
        /// <exception cref="DomainValidationException">Si el cliente o el nivel de servicio no son válidos.</exception>
        public Order RegisterOrder(Customer customer, ServiceLevel serviceLevel, OrderDraft draft)
        {
            EnsureCanRegister(draft);
            Order order = CreateOrder(customer, serviceLevel, draft);
            AddPackage(new Package($"PL-{nextTrackingNumber:000000}", order));
            reception.Receive(order);
            nextOrderNumber++;
            nextArrivalSequence++;
            nextTrackingNumber++;
            auditLog.Push(new RegisterOrderOperation(this, order));
            return order;
        }

        /// <summary>
        /// Pasa todos los pedidos del buffer a la cola de prioridad, en orden de llegada.
        /// Tiempo O(k log n), espacio O(k), k = pedidos en el buffer.
        /// </summary>
        /// <returns>Número de pedidos clasificados.</returns>
        /// <exception cref="DispatchException">Si el buffer está vacío.</exception>
        public int ClassifyReceived()
        {
            if (reception.IsEmpty)
            {
                throw new DispatchException("clasificar los pedidos recibidos", "el buffer de recepción está vacío");
            }

            Order[] classified = reception.ToArray();
            while (reception.TryTakeNext(out Order? order))
            {
                pending.Enqueue(order);
            }

            auditLog.Push(new ClassifyOrdersOperation(this, classified));
            return classified.Length;
        }

        /// <summary>
        /// Despacha el pedido de mayor prioridad en el primer vehículo compatible (RN-01 y RN-02). Si ninguno
        /// sirve, el pedido se queda en la cola. Tiempo O(log n + v·p), espacio O(1), v = vehículos,
        /// p = paquetes por vehículo (el paquete del pedido se localiza en O(1) promedio con la tabla hash).
        /// </summary>
        /// <exception cref="DispatchException">Si la cola está vacía o ningún vehículo es compatible.</exception>
        public DispatchRecord DispatchNext()
        {
            if (pending.IsEmpty)
            {
                throw new DispatchException("despachar el siguiente pedido", "la cola de despacho está vacía");
            }

            // Primero se consulta (Peek) y solo se extrae cuando ya hay vehículo: si falla, la cola no cambia.
            Package package = FindPackage(pending.Peek());
            Vehicle vehicle = SelectVehicle(package);
            pending.Dequeue();
            vehicle.Load(package);
            var record = new DispatchRecord(package, vehicle);
            dispatched.Add(record);
            auditLog.Push(new DispatchOrderOperation(this, record));
            return record;
        }

        /// <summary>
        /// Revierte la operación más reciente de la bitácora. Tiempo: el de la reversión (O(k) registro,
        /// O(k·n) clasificación, O(log n + p) despacho); espacio O(1).
        /// </summary>
        /// <returns>Descripción de la operación revertida.</returns>
        /// <exception cref="DispatchException">
        /// Si la bitácora está vacía o la operación ya no puede revertirse.
        /// </exception>
        public string UndoLast()
        {
            if (auditLog.IsEmpty)
            {
                throw new DispatchException("revertir la última operación", "la bitácora de auditoría está vacía");
            }

            // Se deshace antes de retirar de la pila: si Undo lanza excepción, la operación no se pierde.
            IReversibleOperation operation = auditLog.Peek();
            operation.Undo();
            auditLog.Pop();
            return operation.Description;
        }

        /// <summary>
        /// Busca un envío por número de guía (sin distinguir mayúsculas ni espacios) e informa su etapa.
        /// Tiempo O(1) promedio para localizar el paquete, más O(d + k) para saber su etapa; espacio O(k).
        /// </summary>
        /// <exception cref="DispatchException">Si la guía no existe.</exception>
        public ShipmentReport TrackShipment(string trackingNumber)
        {
            if (!TryTrackShipment(trackingNumber, out ShipmentReport? report))
            {
                throw new DispatchException("buscar el envío", $"no existe la guía '{trackingNumber}'");
            }

            return report;
        }

        /// <summary>
        /// Intenta buscar un envío por número de guía. Tiempo O(1) promedio + O(d + k), espacio O(k).
        /// </summary>
        public bool TryTrackShipment(string trackingNumber, [MaybeNullWhen(false)] out ShipmentReport report)
        {
            report = null;
            if (string.IsNullOrWhiteSpace(trackingNumber)
                || !packagesByTracking.TryGet(trackingNumber.Trim().ToUpperInvariant(), out Package? package))
            {
                return false;
            }

            report = DescribeShipment(package);
            return true;
        }

        /// <summary>Pedidos del buffer en orden de llegada. Tiempo O(k), espacio O(k).</summary>
        public Order[] GetReceived() => reception.ToArray();

        /// <summary>Pedidos de la cola en orden de despacho. Tiempo O(n log n), espacio O(n).</summary>
        public Order[] GetPending() => pending.ToArray();

        /// <summary>Despachos en el orden en que se hicieron. Tiempo O(d), espacio O(d).</summary>
        public DispatchRecord[] GetDispatched() => dispatched.ToArray();

        /// <summary>Copia de la flota. Tiempo O(v), espacio O(v).</summary>
        public Vehicle[] GetFleet() => (Vehicle[])fleet.Clone();

        /// <summary>
        /// Descripciones de la bitácora, de la más reciente a la más antigua. Tiempo O(b), espacio O(b).
        /// </summary>
        public string[] GetAuditLog()
        {
            IReversibleOperation[] operations = auditLog.ToArray();
            var descriptions = new string[operations.Length];
            for (int index = 0; index < operations.Length; index++)
            {
                descriptions[index] = operations[index].Description;
            }

            return descriptions;
        }

        // Reversión del registro. Por el invariante LIFO, este pedido fue el último registrado, así que también
        // se regresan los contadores y el siguiente registro reutiliza su id y su guía.
        internal void WithdrawReceived(Order order)
        {
            if (!TryRemoveFromReception(order))
            {
                throw new DispatchException(
                    $"revertir el registro del pedido {order.Id}", "el pedido ya no está en el buffer de recepción");
            }

            Package package = FindPackage(order);
            packagesByTracking.Remove(package.TrackingNumber);
            packagesByOrderId.Remove(order.Id);
            nextOrderNumber--;
            nextArrivalSequence--;
            nextTrackingNumber--;
        }

        // Reversión de la clasificación: atómica. Primero se comprueba que quepan todos en el buffer; si no,
        // no se mueve ninguno. Por el invariante LIFO, todos siguen en la cola (sus despachos ya se revirtieron).
        internal void ReturnToReception(Order[] orders)
        {
            if (!reception.CanReceive(orders.Length))
            {
                throw new DispatchException(
                    "revertir la clasificación",
                    $"el buffer de recepción no tiene espacio para {orders.Length} pedido(s)");
            }

            foreach (Order order in orders)
            {
                pending.TryRemove(order);
                reception.Receive(order);
            }
        }

        // Reversión del despacho: se descarga el vehículo y el pedido regresa a la cola con su prioridad original.
        internal void ReturnToQueue(DispatchRecord record)
        {
            record.Vehicle.Unload(record.Package);
            dispatched.Remove(record);
            pending.Enqueue(record.Order);
        }

        // Rota el buffer una vuelta completa: saca cada pedido y lo vuelve a recibir, excepto el buscado.
        // Así se conserva el orden FIFO de los demás. Tiempo O(k).
        private bool TryRemoveFromReception(Order target)
        {
            bool found = false;
            int waiting = reception.Count;
            for (int turn = 0; turn < waiting; turn++)
            {
                Order current = reception.TakeNext();
                if (ReferenceEquals(current, target))
                {
                    found = true;
                    continue;
                }

                reception.Receive(current);
            }

            return found;
        }

        private void EnsureCanRegister(OrderDraft draft)
        {
            const string Operation = "registrar el pedido";
            if (draft is null || draft.LineCount == 0)
            {
                throw new DispatchException(Operation, "el pedido debe tener al menos un renglón");
            }

            if (!reception.CanReceive(1))
            {
                throw new DispatchException(Operation, "el buffer de recepción está lleno");
            }
        }

        private Order CreateOrder(Customer customer, ServiceLevel serviceLevel, OrderDraft draft)
        {
            var order = new Order
            {
                Id = $"PED-{nextOrderNumber:0000}",
                Customer = customer,
                ServiceLevel = serviceLevel,
                ArrivalSequence = nextArrivalSequence
            };
            foreach (OrderLine line in draft.GetLines())
            {
                order.AddLine(line);
            }

            return order;
        }

        // Primer ajuste (first fit): el primer vehículo de la flota que cumple cadena de frío y capacidad.
        private Vehicle SelectVehicle(Package package)
        {
            foreach (Vehicle vehicle in fleet)
            {
                if (vehicle.CanLoad(package))
                {
                    return vehicle;
                }
            }

            string vehicleKind = package.RequiresColdChain ? "vehículo refrigerado" : "vehículo";
            throw new DispatchException(
                $"despachar el pedido {package.Order.Id}",
                $"ningún {vehicleKind} tiene {package.WeightKg:0.##} kg disponibles; el pedido sigue en la cola");
        }

        private Package FindPackage(Order order)
        {
            if (!packagesByOrderId.TryGet(order.Id, out Package? found))
            {
                throw new DispatchException(
                    $"localizar el paquete del pedido {order.Id}", "el pedido no tiene paquete");
            }

            return found;
        }

        private void AddPackages(Package[] scenarioPackages)
        {
            foreach (Package package in scenarioPackages)
            {
                AddPackage(package);
            }
        }

        // Los dos índices deben quedar sincronizados: primero se comprueba el pedido y luego se inserta; si la
        // guía está repetida, Add lanza DuplicateKeyException antes de tocar el segundo índice.
        private void AddPackage(Package package)
        {
            if (packagesByOrderId.ContainsKey(package.Order.Id))
            {
                throw new DuplicateKeyException(package.Order.Id, "el índice de paquetes por pedido");
            }

            packagesByTracking.Add(package.TrackingNumber, package);
            packagesByOrderId.Add(package.Order.Id, package);
        }

        // La etapa se deduce de dónde está el paquete: en un vehículo, en el buffer o (si no) en la cola.
        private ShipmentReport DescribeShipment(Package package)
        {
            if (dispatched.TryFind(record => ReferenceEquals(record.Package, package), out DispatchRecord? record))
            {
                return ShipmentReport.Dispatched(package, record.Vehicle);
            }

            ShipmentStatus status = IsInReception(package.Order) ? ShipmentStatus.InReception : ShipmentStatus.Pending;
            return ShipmentReport.Waiting(package, status);
        }

        private bool IsInReception(Order order)
        {
            foreach (Order received in reception.ToArray())
            {
                if (ReferenceEquals(received, order))
                {
                    return true;
                }
            }

            return false;
        }

        private static SampleScenario WithoutOrders(SampleScenario scenario)
        {
            return new SampleScenario
            {
                Nodes = scenario.Nodes,
                Edges = scenario.Edges,
                Medicines = scenario.Medicines,
                Customers = scenario.Customers,
                Orders = [],
                Packages = [],
                Vehicles = scenario.Vehicles
            };
        }

        // El siguiente pedido, la siguiente llegada y la siguiente guía van después de los del escenario.
        private void ContinueNumberingAfter(SampleScenario scenario)
        {
            nextOrderNumber = scenario.OrderCount + 1;
            nextArrivalSequence = FindHighestArrival(scenario.Orders) + 1;
            nextTrackingNumber = scenario.PackageCount + 1;
        }

        private static long FindHighestArrival(Order[] orders)
        {
            long highest = 0;
            foreach (Order order in orders)
            {
                highest = Math.Max(highest, order.ArrivalSequence);
            }

            return highest;
        }
    }
}
