using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.Tests.Domain;

namespace PharmacyLogistics.Tests.Services
{
    public class CustomerRegistryTests
    {
        private static readonly DistributionNode Warehouse =
            TestEntities.CreateNode("ALM-00", NodeType.CentralWarehouse);
        private static readonly DistributionNode FirstAddress = TestEntities.CreateDeliveryNode("DOM-01");
        private static readonly DistributionNode SecondAddress = TestEntities.CreateDeliveryNode("DOM-02");

        // Escenario pequeño: almacén, dos domicilios y dos clientes que comparten el primer domicilio.
        private static CustomerRegistry CreateRegistry()
        {
            var scenario = new SampleScenario
            {
                Nodes = [Warehouse, FirstAddress, SecondAddress],
                Edges = [],
                Medicines = [],
                Customers = [new Customer("CLI-01", "Ana", FirstAddress), new Customer("CLI-02", "Luis", FirstAddress)],
                Orders = [],
                Packages = [],
                Vehicles = []
            };
            return new CustomerRegistry(scenario);
        }

        [Fact]
        public void Constructor_LoadsScenarioCustomersAndOnlyDeliveryAddresses()
        {
            CustomerRegistry registry = CreateRegistry();

            Assert.Equal(2, registry.Count);
            Assert.Equal(new[] { "CLI-01", "CLI-02" }, Ids(registry.GetCustomers()));
            Assert.Equal(new[] { FirstAddress, SecondAddress }, registry.GetDeliveryAddresses());
        }

        [Fact]
        public void Register_AssignsConsecutiveIdsAndAllowsSharedAddress()
        {
            CustomerRegistry registry = CreateRegistry();

            Customer first = registry.Register("  María López  ", FirstAddress);
            Customer second = registry.Register("Jorge Díaz", SecondAddress);

            Assert.Equal(("CLI-03", "María López"), (first.Id, first.Name));
            Assert.Same(FirstAddress, first.DeliveryNode);
            Assert.Equal("CLI-04", second.Id);
            Assert.Equal(new[] { "CLI-01", "CLI-02", "CLI-03", "CLI-04" }, Ids(registry.GetCustomers()));
        }

        [Fact]
        public void Register_InvalidData_ThrowsAndDoesNotConsumeId()
        {
            CustomerRegistry registry = CreateRegistry();
            DistributionNode foreignAddress = TestEntities.CreateDeliveryNode("DOM-99");

            Assert.Throws<DomainValidationException>(() => registry.Register("   ", FirstAddress));
            Assert.Throws<DomainValidationException>(() => registry.Register("Ana", null!));
            Assert.Throws<DomainValidationException>(() => registry.Register("Ana", Warehouse));
            var exception = Assert.Throws<DomainValidationException>(() => registry.Register("Ana", foreignAddress));

            Assert.Contains("domicilios de entrega de la red", exception.Message);
            Assert.Equal(2, registry.Count);
            Assert.Equal("CLI-03", registry.Register("Ana", SecondAddress).Id);
        }

        [Fact]
        public void Constructor_NullScenario_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new CustomerRegistry(null!));
        }

        private static string[] Ids(Customer[] customers)
        {
            var ids = new string[customers.Length];
            for (int index = 0; index < customers.Length; index++)
            {
                ids[index] = customers[index].Id;
            }

            return ids;
        }
    }
}
