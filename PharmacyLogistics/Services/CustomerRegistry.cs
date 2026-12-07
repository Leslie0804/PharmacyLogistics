using PharmacyLogistics.DataStructures;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Registro de clientes: arranca con los clientes del escenario y permite dar de alta clientes nuevos en
    /// un domicilio de entrega de la red. Varios clientes pueden compartir el mismo domicilio. Las altas no se
    /// guardan en la bitácora de despacho, así que no se pueden revertir con "Deshacer".
    /// </summary>
    public sealed class CustomerRegistry
    {
        private readonly LinkedSequence<Customer> customers = new();
        private readonly DistributionNode[] deliveryAddresses;
        private int nextCustomerNumber;

        /// <summary>
        /// Crea el registro con los clientes y domicilios del escenario. Tiempo O(c + V), espacio O(c + V).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el escenario es nulo.</exception>
        public CustomerRegistry(SampleScenario scenario)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenario), "El registro de clientes necesita un escenario.");
            }

            foreach (Customer customer in scenario.Customers)
            {
                customers.Add(customer);
            }

            deliveryAddresses = DistributionNode.SelectByType(scenario.Nodes, NodeType.DeliveryAddress);
            nextCustomerNumber = scenario.CustomerCount + 1;
        }

        public int Count => customers.Count;

        /// <summary>
        /// Da de alta un cliente con id automático (CLI-16, CLI-17, …) en un domicilio de la red.
        /// Tiempo O(V) por la comprobación del domicilio, espacio O(1).
        /// </summary>
        /// <exception cref="DomainValidationException">
        /// Si el nombre está vacío, falta el domicilio o el domicilio no es uno de los de la red.
        /// </exception>
        public Customer Register(string name, DistributionNode deliveryNode)
        {
            DomainRules.RequireNotNull(deliveryNode, "domicilio del cliente");
            if (!IsNetworkAddress(deliveryNode))
            {
                throw new DomainValidationException(
                    "domicilio del cliente", "debe ser uno de los domicilios de entrega de la red");
            }

            var customer = new Customer($"CLI-{nextCustomerNumber:00}", name, deliveryNode);
            customers.Add(customer);
            nextCustomerNumber++;
            return customer;
        }

        /// <summary>Clientes en orden de alta. Tiempo O(c), espacio O(c).</summary>
        public Customer[] GetCustomers() => customers.ToArray();

        /// <summary>Copia de los domicilios de entrega de la red. Tiempo O(a), espacio O(a).</summary>
        public DistributionNode[] GetDeliveryAddresses() => (DistributionNode[])deliveryAddresses.Clone();

        private bool IsNetworkAddress(DistributionNode node)
        {
            foreach (DistributionNode address in deliveryAddresses)
            {
                if (ReferenceEquals(address, node))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
