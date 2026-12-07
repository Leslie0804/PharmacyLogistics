using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Services;

namespace PharmacyLogistics.Tests.Integration
{
    /// <summary>
    /// Pruebas de integración: usan el escenario real (semilla 2026) y combinan varios servicios en un mismo flujo,
    /// como lo hace la interfaz. Las pruebas unitarias, en cambio, prueban una clase con datos pequeños propios.
    /// </summary>
    [Trait("Category", "Integration")]
    public class EndToEndScenarioTests
    {
        private const string Warehouse = "ALM-00";
        private const int DispatchCount = 20;

        // Las guías son consecutivas: el escenario trae PL-000001..PL-000080, así que el primer pedido nuevo
        // recibe la PL-000081.
        private const string NewTrackingNumber = "PL-000081";

        private readonly SampleScenario scenario = new SampleScenarioGenerator().Generate();

        [Fact]
        public void AllServices_ShareTheSameScenarioOfTheRequiredSize()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var routing = new RoutingService(scenario);
            var dispatch = new DispatchService(scenario);

            Assert.Equal((17, 17), (scenario.NodeCount, routing.NodeCount));
            Assert.Single(DistinctLabels(ConnectedComponents.Label(scenario.Nodes, scenario.Edges)));
            Assert.Equal((55, 55), (scenario.MedicineCount, catalog.Count));
            Assert.Equal(35, scenario.CountMedicines(StorageType.Ambient));
            Assert.Equal(15, scenario.CountMedicines(StorageType.Refrigerated));
            Assert.Equal(5, scenario.CountMedicines(StorageType.Controlled));
            Assert.Equal((80, 80, 8), (dispatch.PendingCount, scenario.PackageCount, scenario.VehicleCount));
        }

        // Así arranca la interfaz: cola vacía, 15 clientes; un cliente nuevo puede hacer un pedido que recibe la
        // guía siguiente a las del escenario y se despacha.
        [Fact]
        public void ProgramStart_EmptyQueue_NewCustomerOrderIsDispatched()
        {
            DispatchService dispatch = DispatchService.CreateWithEmptyQueue(scenario);
            var customers = new CustomerRegistry(scenario);
            Assert.Equal((0, 0, 15), (dispatch.PendingCount, dispatch.ReceivedCount, customers.Count));

            Customer customer = customers.Register("Cliente de integración", customers.GetDeliveryAddresses()[0]);
            var draft = new OrderDraft();
            draft.AddLine(scenario.Medicines[0], 1);
            Order order = dispatch.RegisterOrder(customer, ServiceLevel.Standard, draft);
            dispatch.ClassifyReceived();

            Assert.Equal(("CLI-16", "PED-0081"), (customer.Id, order.Id));
            Assert.Equal(NewTrackingNumber, dispatch.DispatchNext().Package.TrackingNumber);
            Assert.Equal(0, dispatch.PendingCount);
        }

        // Catálogo → pedido → buffer → cola de prioridad → vehículo, con el seguimiento por guía en cada etapa.
        [Fact]
        public void NewOrder_WithCatalogMedicine_IsTrackedThroughEveryStage()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var dispatch = new DispatchService(scenario);

            Order order = RegisterExpressOrder(dispatch, catalog.FindByCode("MED-0001"));
            ShipmentReport received = dispatch.TrackShipment(NewTrackingNumber);
            Assert.Equal((order.Id, ShipmentStatus.InReception), (received.Order.Id, received.Status));

            dispatch.ClassifyReceived();
            Assert.Equal(ShipmentStatus.Pending, dispatch.TrackShipment(NewTrackingNumber).Status);

            DispatchUntil(dispatch, order);
            ShipmentReport report = dispatch.TrackShipment(NewTrackingNumber.ToLowerInvariant());
            Assert.Equal(ShipmentStatus.Dispatched, report.Status);
            Assert.True(report.TryGetVehicle(out Vehicle? vehicle));
            Assert.True(vehicle.CurrentLoadKg >= report.Package.WeightKg);
        }

        // La cola de prioridad (despacho) y QuickSort por urgencia aplican la misma regla RN-08: los primeros
        // pedidos despachados tienen exactamente las urgencias de los primeros paquetes ordenados.
        [Fact]
        public void DispatchOrder_FollowsPriority_AndMatchesTheUrgencySort()
        {
            var dispatch = new DispatchService(scenario);
            var sorting = new PackageSortingService(scenario, new QuickSorter<Package>());
            var dispatchComparer = new OrderDispatchComparer();

            DispatchRecord[] records = DispatchSeveral(dispatch, DispatchCount);
            Package[] sorted = sorting.Sort(PackageSortCriterion.Urgency).GetPackages();

            for (int index = 0; index < records.Length; index++)
            {
                Assert.Equal(sorted[index].Urgency, records[index].Package.Urgency);
                if (index > 0)
                {
                    Assert.True(dispatchComparer.Compare(records[index - 1].Order, records[index].Order) > 0);
                }
            }
        }

        // La pila de auditoría revierte todo, en orden inverso, hasta dejar el estado inicial.
        [Fact]
        public void UndoingEveryOperation_RestoresTheInitialState()
        {
            var dispatch = new DispatchService(scenario);
            RegisterExpressOrder(dispatch, scenario.Medicines[0]);
            dispatch.ClassifyReceived();
            DispatchSeveral(dispatch, DispatchCount);
            Assert.Equal(DispatchCount + 2, dispatch.AuditLogCount);

            while (dispatch.AuditLogCount > 0)
            {
                dispatch.UndoLast();
            }

            Assert.Equal((0, 80, 0), (dispatch.ReceivedCount, dispatch.PendingCount, dispatch.DispatchedCount));
            Assert.False(dispatch.TryTrackShipment(NewTrackingNumber, out _));
            Assert.All(dispatch.GetFleet(), vehicle => Assert.Equal(0, vehicle.PackageCount));
            Assert.Throws<DispatchException>(() => dispatch.UndoLast());
        }

        // Un medicamento dado de alta en el catálogo (ABB + tabla hash) se puede pedir; darlo de baja después
        // no afecta a los pedidos que ya lo tienen.
        [Fact]
        public void RegisteredMedicine_CanBeOrdered_AndRemovingItKeepsTheOrder()
        {
            var catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            var dispatch = new DispatchService(scenario);

            Medicine medicine = catalog.Register(CreateRegistration());
            Assert.Same(medicine, catalog.FindByCode(medicine.Code.ToLowerInvariant()));
            Assert.Contains(medicine, catalog.GetAlphabetical());

            Order order = RegisterExpressOrder(dispatch, medicine);
            catalog.Remove(medicine.Code);

            Assert.False(catalog.TryFindByCode(medicine.Code, out _));
            Assert.Equal(medicine.Code, order.GetLines()[0].Medicine.Code);
            Assert.Equal(order.Id, dispatch.TrackShipment(NewTrackingNumber).Order.Id);
        }

        // Despacho → ruta: hay ruta del almacén al destino de cada paquete despachado; si se cierran todos los
        // tramos del destino, el resultado es "sin ruta" (sin excepción) y al reabrirlos vuelve la misma ruta.
        [Fact]
        public void DispatchedPackage_HasARoute_AndClosingItsRoadsLeavesItUnreachable()
        {
            var dispatch = new DispatchService(scenario);
            var routing = new RoutingService(scenario);
            string destination = dispatch.DispatchNext().Package.Destination.Id;

            RoutePlan plan = routing.PlanRoute(Warehouse, destination);
            Assert.True(plan.IsReachable);
            Assert.Equal(destination, plan.GetNodes()[^1].Id);

            CloseEveryRoadOf(routing, destination);
            RoutePlan blocked = routing.PlanRoute(Warehouse, destination);
            Assert.False(blocked.IsReachable);
            Assert.Throws<RouteException>(() => blocked.TotalKm);

            routing.ReopenAllRoads();
            Assert.Equal(plan.TotalKm, routing.PlanRoute(Warehouse, destination).TotalKm);
        }

        [Fact]
        public void EveryNode_IsReachableFromTheWarehouse()
        {
            var routing = new RoutingService(scenario);

            foreach (DistributionNode node in routing.GetNodes())
            {
                RoutePlan plan = routing.PlanRoute(Warehouse, node.Id);
                Assert.True(plan.IsReachable, $"{node.Id} debería ser alcanzable.");
                Assert.Equal(node.Id, plan.Destination.Id);
            }
        }

        // Motor de benchmark de ordenamiento con QuickSort real, de punta a punta: resultados verificados y
        // cancelación a mitad (como el botón "Cancelar") que conserva lo ya medido.
        [Fact]
        public void SortBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway()
        {
            var settings = new SortBenchmarkSettings
            {
                Sizes = [500, 2_000],
                Repetitions = 2,
                JitWarmUpDuration = TimeSpan.Zero
            };

            using var neverCancels = new CancellingProgress<SortBenchmarkResult>(int.MaxValue);
            SortBenchmarkResult[] results = new SortBenchmark(settings, new QuickSorter<int>())
                .Run(neverCancels, CancellationToken.None);
            Assert.All(results, result => Assert.True(result.IsVerified));

            using var cancelling = new CancellingProgress<SortBenchmarkResult>(2);
            Assert.Throws<OperationCanceledException>(
                () => new SortBenchmark(settings, new QuickSorter<int>()).Run(cancelling, cancelling.Token));
            Assert.Equal(2, cancelling.ReportCount);
        }

        [Fact]
        public void SearchBenchmark_SmallRun_IsVerified_AndCanBeCancelledMidway()
        {
            var settings = new SearchBenchmarkSettings
            {
                Sizes = [500, 2_000],
                QueryCount = 200,
                Repetitions = 2,
                JitWarmUpDuration = TimeSpan.Zero
            };

            SearchBenchmarkResult[] results = new SearchBenchmark(settings).Run(CancellationToken.None);
            Assert.All(results, result => Assert.True(result.IsVerified));

            using var cancelling = new CancellingProgress<SearchBenchmarkResult>(4);
            Assert.Throws<OperationCanceledException>(
                () => new SearchBenchmark(settings).Run(cancelling, cancelling.Token));
            Assert.Equal(4, cancelling.ReportCount);
        }

        private Order RegisterExpressOrder(DispatchService dispatch, Medicine medicine)
        {
            var draft = new OrderDraft();
            draft.AddLine(medicine, 2);
            return dispatch.RegisterOrder(scenario.Customers[0], ServiceLevel.Express, draft);
        }

        private static void DispatchUntil(DispatchService dispatch, Order order)
        {
            while (dispatch.DispatchNext().Order.Id != order.Id)
            {
            }
        }

        private static DispatchRecord[] DispatchSeveral(DispatchService dispatch, int count)
        {
            var records = new DispatchRecord[count];
            for (int index = 0; index < count; index++)
            {
                records[index] = dispatch.DispatchNext();
            }

            return records;
        }

        private static void CloseEveryRoadOf(RoutingService routing, string nodeId)
        {
            foreach (RoadEdge road in routing.GetRoads())
            {
                if (road.From.Id == nodeId || road.To.Id == nodeId)
                {
                    routing.CloseRoad(road.From.Id, road.To.Id);
                }
            }
        }

        private static MedicineRegistration CreateRegistration()
        {
            return new MedicineRegistration
            {
                GenericName = "Medicamento de integración",
                StorageType = StorageType.Refrigerated,
                WeightKg = 0.25,
                Price = 99.50m,
                BatchExpirationDate = SampleScenarioGenerator.ReferenceDate.AddDays(180),
                BatchQuantity = 40
            };
        }

        private static int[] DistinctLabels(int[] labels)
        {
            var distinct = new int[labels.Length];
            int count = 0;
            foreach (int label in labels)
            {
                if (Array.IndexOf(distinct, label, 0, count) < 0)
                {
                    distinct[count++] = label;
                }
            }

            return distinct[..count];
        }

        /// <summary>Cuenta los reportes y cancela el token al llegar al reporte indicado (como "Cancelar").</summary>
        private sealed class CancellingProgress<T>(int cancelAfter) : IProgress<T>, IDisposable
        {
            private readonly CancellationTokenSource cancellation = new();

            public CancellationToken Token => cancellation.Token;

            public int ReportCount { get; private set; }

            public void Report(T value)
            {
                ReportCount++;
                if (ReportCount == cancelAfter)
                {
                    cancellation.Cancel();
                }
            }

            public void Dispose() => cancellation.Dispose();
        }
    }
}
