using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public class ShipmentTrackingTests
    {
        private static DispatchService CreateServiceWithOneOrder()
        {
            Order order = DispatchTestScenario.CreateOrder(1, ServiceLevel.Standard, StorageType.Ambient);
            SampleScenario scenario = DispatchTestScenario.Create([order], DispatchTestScenario.CreateMixedFleet());
            return new DispatchService(scenario);
        }

        private static Order RegisterNewOrder(DispatchService service)
        {
            return service.RegisterOrder(DispatchTestScenario.Customer, ServiceLevel.Express,
                DispatchTestScenario.CreateDraft(StorageType.Ambient));
        }

        // Auditoría de la Fase 7: el reporte no acepta un paquete ni un vehículo nulos.
        [Fact]
        public void ShipmentReportFactories_RejectNulls()
        {
            Package package = new SampleScenarioGenerator().Generate().Packages[0];

            Assert.Throws<ArgumentNullException>(() => ShipmentReport.Waiting(null!, ShipmentStatus.InReception));
            Vehicle vehicle = Vehicle.CreateStandard("X", 1);
            Assert.Throws<ArgumentNullException>(() => ShipmentReport.Dispatched(null!, vehicle));
            Assert.Throws<ArgumentNullException>(() => ShipmentReport.Dispatched(package, null!));
        }

        [Fact]
        public void TrackShipment_OrderInQueue_IsPendingIgnoringCaseAndSpaces()
        {
            DispatchService service = CreateServiceWithOneOrder();

            ShipmentReport report = service.TrackShipment("  pl-000001 ");

            Assert.Equal(ShipmentStatus.Pending, report.Status);
            Assert.Equal("PED-0001", report.Order.Id);
            Assert.False(report.TryGetVehicle(out _));
        }

        [Fact]
        public void TrackShipment_AfterDispatch_IsDispatchedWithVehicle()
        {
            DispatchService service = CreateServiceWithOneOrder();
            service.DispatchNext();

            ShipmentReport report = service.TrackShipment("PL-000001");

            Assert.Equal(ShipmentStatus.Dispatched, report.Status);
            Assert.True(report.TryGetVehicle(out Vehicle? vehicle));
            Assert.Equal("PHL-101", vehicle.Plate);
        }

        [Fact]
        public void TrackShipment_NewOrder_IsSearchableFromReceptionToQueue()
        {
            DispatchService service = CreateServiceWithOneOrder();
            RegisterNewOrder(service);

            Assert.Equal(ShipmentStatus.InReception, service.TrackShipment("PL-000002").Status);
            service.ClassifyReceived();
            Assert.Equal(ShipmentStatus.Pending, service.TrackShipment("PL-000002").Status);
        }

        [Fact]
        public void TrackShipment_AfterUndoingRegistration_IsNoLongerFound()
        {
            DispatchService service = CreateServiceWithOneOrder();
            RegisterNewOrder(service);

            service.UndoLast();

            Assert.False(service.TryTrackShipment("PL-000002", out _));
            var exception = Assert.Throws<DispatchException>(() => service.TrackShipment("PL-000002"));
            Assert.Contains("no existe la guía", exception.Message);
            Assert.Equal("PED-0002", RegisterNewOrder(service).Id);
            Assert.Equal(ShipmentStatus.InReception, service.TrackShipment("PL-000002").Status);
        }

        [Fact]
        public void TryTrackShipment_EmptyOrUnknown_ReturnsFalse()
        {
            DispatchService service = CreateServiceWithOneOrder();

            Assert.False(service.TryTrackShipment("", out _));
            Assert.False(service.TryTrackShipment("PL-999999", out _));
        }

        [Fact]
        public void SampleScenario_All80TrackingNumbersAreSearchable()
        {
            var service = new DispatchService(new SampleScenarioGenerator().Generate());

            for (int number = 1; number <= 80; number++)
            {
                Assert.True(service.TryTrackShipment($"PL-{number:000000}", out _), $"PL-{number:000000}");
            }
        }

        [Fact]
        public void Constructor_DuplicateTrackingNumber_ThrowsDuplicateKeyException()
        {
            Order first = DispatchTestScenario.CreateOrder(1, ServiceLevel.Standard, StorageType.Ambient);
            Order second = DispatchTestScenario.CreateOrder(2, ServiceLevel.Standard, StorageType.Ambient);
            var scenario = new SampleScenario
            {
                Nodes = [DispatchTestScenario.Customer.DeliveryNode],
                Edges = [],
                Medicines = [],
                Customers = [DispatchTestScenario.Customer],
                Orders = [first, second],
                Packages = [new Package("PL-000001", first), new Package("PL-000001", second)],
                Vehicles = DispatchTestScenario.CreateMixedFleet()
            };

            Assert.Throws<DuplicateKeyException>(() => new DispatchService(scenario));
        }
    }
}
