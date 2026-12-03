using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera el escenario de ejemplo completo de forma determinista: todos los generadores comparten un
    /// único <see cref="Random"/> con semilla fija 2026 y se llaman siempre en el mismo orden, así que
    /// cada ejecución produce exactamente los mismos datos.
    /// </summary>
    public sealed class SampleScenarioGenerator
    {
        public const int Seed = 2026;

        /// <summary>Fecha de referencia fija para las caducidades (inicio supuesto del proyecto).</summary>
        public static readonly DateOnly ReferenceDate = new(2026, 11, 20);

        /// <summary>Genera el escenario. Tiempo O(V² + m + p), espacio O(V² + m + p).</summary>
        public SampleScenario Generate()
        {
            var random = new Random(Seed);
            var network = new LogisticsNetworkGenerator(random);
            DistributionNode[] nodes = network.CreateNodes();
            Medicine[] medicines = new MedicineCatalogGenerator(random, ReferenceDate).CreateCatalog();
            var commerce = new CustomerOrderGenerator(random);
            Customer[] customers = commerce.CreateCustomers(nodes);
            Order[] orders = commerce.CreateOrders(customers, medicines);
            return new SampleScenario
            {
                Nodes = nodes,
                Edges = network.CreateEdges(nodes),
                Medicines = medicines,
                Customers = customers,
                Orders = orders,
                Packages = CustomerOrderGenerator.CreatePackages(orders),
                Vehicles = new FleetGenerator(random).CreateFleet()
            };
        }
    }
}
