using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>
    /// Genera 15 clientes ficticios repartidos entre los domicilios de entrega, pedidos con 1 a 4 medicamentos
    /// distintos y un paquete con número de guía único por pedido.
    /// </summary>
    public sealed class CustomerOrderGenerator
    {
        public const int CustomerCount = 15;
        public const int OrderCount = 80;

        // [SUPUESTO] Proporción de pedidos con servicio Express.
        private const double ExpressProbability = 0.30;
        private const int MaxLinesPerOrder = 4;
        private const int MaxQuantityPerLine = 5;

        private static readonly string[] FirstNames =
        [
            "María", "José", "Guadalupe", "Juan", "Ana", "Luis", "Rosa", "Carlos", "Laura", "Jorge",
            "Patricia", "Miguel", "Elena", "Fernando", "Sofía", "Ricardo", "Adriana", "Héctor", "Lucía", "Andrés"
        ];

        private static readonly string[] LastNames =
        [
            "Hernández", "García", "Martínez", "López", "González", "Pérez", "Rodríguez", "Sánchez", "Ramírez",
            "Cruz", "Flores", "Gómez", "Morales", "Vázquez", "Reyes", "Jiménez", "Torres", "Díaz", "Ruiz", "Mendoza"
        ];

        private readonly Random random;

        /// <summary>Crea el generador con la fuente aleatoria del escenario (semilla fija). Tiempo O(1).</summary>
        /// <exception cref="ArgumentNullException">Si la fuente aleatoria es nula.</exception>
        public CustomerOrderGenerator(Random random)
        {
            this.random = random ?? throw new ArgumentNullException(
                nameof(random), "El generador de pedidos necesita una fuente de números aleatorios.");
        }

        /// <summary>
        /// Crea 15 clientes: los primeros ocupan un domicilio cada uno (así ningún domicilio queda sin cliente)
        /// y los restantes comparten un domicilio elegido al azar. Tiempo O(V + c), espacio O(V + c).
        /// </summary>
        /// <exception cref="ArgumentNullException">Si los nodos son nulos.</exception>
        /// <exception cref="ArgumentException">Si la red no tiene domicilios de entrega.</exception>
        public Customer[] CreateCustomers(DistributionNode[] nodes)
        {
            DistributionNode[] addresses = SelectDeliveryAddresses(nodes);
            var customers = new Customer[CustomerCount];
            for (int index = 0; index < CustomerCount; index++)
            {
                DistributionNode address = index < addresses.Length
                    ? addresses[index]
                    : addresses[random.Next(addresses.Length)];
                customers[index] = new Customer($"CLI-{index + 1:00}", CreatePersonName(), address);
            }

            return customers;
        }

        /// <summary>Crea 80 pedidos con orden de llegada 1..80. Tiempo O(p), espacio O(p).</summary>
        /// <exception cref="ArgumentNullException">Si los clientes o el catálogo son nulos.</exception>
        public Order[] CreateOrders(Customer[] customers, Medicine[] catalog)
        {
            RequireArray(customers, nameof(customers));
            RequireArray(catalog, nameof(catalog));
            var orders = new Order[OrderCount];
            for (int index = 0; index < OrderCount; index++)
            {
                orders[index] = CreateOrder(index, customers);
                AddLines(orders[index], catalog);
            }

            return orders;
        }

        /// <summary>Crea un paquete por pedido con guías PL-000001, PL-000002, … Tiempo O(p), espacio O(p).</summary>
        /// <exception cref="ArgumentNullException">Si los pedidos son nulos.</exception>
        public static Package[] CreatePackages(Order[] orders)
        {
            RequireArray(orders, nameof(orders));
            var packages = new Package[orders.Length];
            for (int index = 0; index < orders.Length; index++)
            {
                packages[index] = new Package($"PL-{index + 1:000000}", orders[index]);
            }

            return packages;
        }

        private static void RequireArray<T>(T[] values, string parameterName)
        {
            if (values is null)
            {
                throw new ArgumentNullException(parameterName, "El generador de pedidos no admite arreglos nulos.");
            }
        }

        private Order CreateOrder(int index, Customer[] customers)
        {
            return new Order
            {
                Id = $"PED-{index + 1:0000}",
                Customer = customers[random.Next(customers.Length)],
                ServiceLevel = NextServiceLevel(),
                ArrivalSequence = index + 1
            };
        }

        private ServiceLevel NextServiceLevel()
        {
            return random.NextDouble() < ExpressProbability ? ServiceLevel.Express : ServiceLevel.Standard;
        }

        private void AddLines(Order order, Medicine[] catalog)
        {
            int lineCount = random.Next(1, MaxLinesPerOrder + 1);
            while (order.LineCount < lineCount)
            {
                Medicine medicine = catalog[random.Next(catalog.Length)];
                if (!ContainsMedicine(order, medicine))
                {
                    order.AddLine(new OrderLine(medicine, random.Next(1, MaxQuantityPerLine + 1)));
                }
            }
        }

        private static bool ContainsMedicine(Order order, Medicine medicine)
        {
            foreach (OrderLine line in order.GetLines())
            {
                if (ReferenceEquals(line.Medicine, medicine))
                {
                    return true;
                }
            }

            return false;
        }

        private static DistributionNode[] SelectDeliveryAddresses(DistributionNode[] nodes)
        {
            RequireArray(nodes, nameof(nodes));
            DistributionNode[] addresses = DistributionNode.SelectByType(nodes, NodeType.DeliveryAddress);
            if (addresses.Length == 0)
            {
                throw new ArgumentException("La red no tiene domicilios de entrega para los clientes.", nameof(nodes));
            }

            return addresses;
        }

        private string CreatePersonName()
        {
            string firstName = FirstNames[random.Next(FirstNames.Length)];
            string lastName = LastNames[random.Next(LastNames.Length)];
            string secondLastName = LastNames[random.Next(LastNames.Length)];
            return $"{firstName} {lastName} {secondLastName}";
        }
    }
}
