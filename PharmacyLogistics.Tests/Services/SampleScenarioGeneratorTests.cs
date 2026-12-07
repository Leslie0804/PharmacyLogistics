using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics.Tests.Services
{
    public class SampleScenarioGeneratorTests
    {
        private static readonly SampleScenario Scenario = new SampleScenarioGenerator().Generate();

        [Fact]
        public void Generate_Twice_ProducesIdenticalScenario()
        {
            SampleScenario other = new SampleScenarioGenerator().Generate();

            Assert.Equal(DescribeNetwork(Scenario), DescribeNetwork(other));
            Assert.Equal(DescribeCatalog(Scenario), DescribeCatalog(other));
            Assert.Equal(DescribeOrders(Scenario), DescribeOrders(other));
        }

        // Auditoría de la Fase 7: los generadores validan sus arreglos de entrada.
        [Fact]
        public void Generators_NullArrays_ThrowArgumentNullException()
        {
            var orderGenerator = new CustomerOrderGenerator(new Random(1));

            Assert.Throws<ArgumentNullException>(() => orderGenerator.CreateCustomers(null!));
            Assert.Throws<ArgumentNullException>(() => orderGenerator.CreateOrders(null!, Scenario.Medicines));
            Assert.Throws<ArgumentNullException>(() => orderGenerator.CreateOrders(Scenario.Customers, null!));
            Assert.Throws<ArgumentNullException>(() => CustomerOrderGenerator.CreatePackages(null!));
            Assert.Throws<ArgumentNullException>(() => new LogisticsNetworkGenerator(new Random(1)).CreateEdges(null!));
        }

        [Fact]
        public void Network_HasOneWarehouseFourDistributorsAndTwelveAddresses()
        {
            Assert.Equal(17, Scenario.NodeCount);
            Assert.Equal(1, Scenario.CountNodes(NodeType.CentralWarehouse));
            Assert.Equal(4, Scenario.CountNodes(NodeType.CollectionCenter));
            Assert.Equal(12, Scenario.CountNodes(NodeType.DeliveryAddress));
        }

        [Fact]
        public void Network_DistributorsAreNamedDistribuidora()
        {
            foreach (DistributionNode node in DistributionNode.SelectByType(Scenario.Nodes, NodeType.CollectionCenter))
            {
                Assert.StartsWith("DIS-", node.Id);
                Assert.StartsWith("Distribuidora ", node.Name);
            }
        }

        [Fact]
        public void Network_IsConnected()
        {
            DistributionNode[] nodes = Scenario.Nodes;
            int[] component = ConnectedComponents.Label(nodes, Scenario.Edges);

            for (int i = 1; i < nodes.Length; i++)
            {
                Assert.Equal(component[0], component[i]);
            }
        }

        [Fact]
        public void Network_EdgesArePositiveAndNotRepeated()
        {
            RoadEdge[] edges = Scenario.Edges;
            for (int i = 0; i < edges.Length; i++)
            {
                Assert.True(edges[i].DistanceKm > 0);
                for (int j = i + 1; j < edges.Length; j++)
                {
                    Assert.False(
                        SameEndpoints(edges[i], edges[j]), $"Tramo repetido: {edges[i].From.Id}-{edges[i].To.Id}");
                }
            }
        }

        [Fact]
        public void Catalog_Has55MedicinesOnePerGenericName()
        {
            Assert.Equal(55, Scenario.MedicineCount);
            Assert.Equal(35, Scenario.CountMedicines(StorageType.Ambient));
            Assert.Equal(15, Scenario.CountMedicines(StorageType.Refrigerated));
            Assert.Equal(5, Scenario.CountMedicines(StorageType.Controlled));
            Assert.All(Scenario.Medicines, medicine => Assert.DoesNotContain("caja con", medicine.GenericName));
        }

        [Fact]
        public void Catalog_CodesAndNamesAreUnique()
        {
            Medicine[] medicines = Scenario.Medicines;
            for (int i = 0; i < medicines.Length; i++)
            {
                for (int j = i + 1; j < medicines.Length; j++)
                {
                    Assert.NotEqual(medicines[i].Code, medicines[j].Code);
                    Assert.NotEqual(medicines[i].GenericName, medicines[j].GenericName);
                }
            }
        }

        [Fact]
        public void Catalog_BatchesExpireAfterFixedReferenceDate()
        {
            DateOnly referenceDate = SampleScenarioGenerator.ReferenceDate;
            foreach (Medicine medicine in Scenario.Medicines)
            {
                Assert.InRange(medicine.BatchCount, 1, 3);
                foreach (Batch batch in medicine.GetBatches())
                {
                    Assert.InRange(batch.ExpirationDate, referenceDate.AddDays(60), referenceDate.AddDays(1095));
                }
            }
        }

        [Fact]
        public void Orders_HaveLinesAndPackagesHaveUniqueTrackingNumbers()
        {
            Package[] packages = Scenario.Packages;
            Assert.Equal(Scenario.OrderCount, packages.Length);
            for (int i = 0; i < packages.Length; i++)
            {
                Assert.InRange(packages[i].Order.LineCount, 1, 4);
                Assert.Equal(NodeType.DeliveryAddress, packages[i].Destination.NodeType);
                for (int j = i + 1; j < packages.Length; j++)
                {
                    Assert.NotEqual(packages[i].TrackingNumber, packages[j].TrackingNumber);
                }
            }
        }

        [Fact]
        public void Customers_FifteenCoveringEveryDeliveryAddress()
        {
            Customer[] customers = Scenario.Customers;
            Assert.Equal(15, customers.Length);
            Assert.All(customers, customer => Assert.Equal(NodeType.DeliveryAddress, customer.DeliveryNode.NodeType));
            foreach (DistributionNode address in DistributionNode.SelectByType(Scenario.Nodes, NodeType.DeliveryAddress))
            {
                Assert.Contains(customers, customer => ReferenceEquals(customer.DeliveryNode, address));
            }
        }

        [Fact]
        public void Fleet_HasRefrigeratedVehiclesForEveryColdChainPackage()
        {
            double largestRefrigeratedCapacity = 0;
            foreach (Vehicle vehicle in Scenario.Vehicles)
            {
                if (vehicle.IsRefrigerated)
                {
                    largestRefrigeratedCapacity = Math.Max(largestRefrigeratedCapacity, vehicle.CapacityKg);
                }
            }

            Assert.Equal(8, Scenario.VehicleCount);
            foreach (Package package in Scenario.Packages)
            {
                Assert.True(!package.RequiresColdChain || package.WeightKg <= largestRefrigeratedCapacity);
            }
        }

        private static bool SameEndpoints(RoadEdge first, RoadEdge second)
        {
            return (first.From.Id == second.From.Id && first.To.Id == second.To.Id)
                || (first.From.Id == second.To.Id && first.To.Id == second.From.Id);
        }

        private static string DescribeNetwork(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (DistributionNode node in scenario.Nodes)
            {
                text.Append($"{node.Id}|{node.PostalCode}|{node.X}|{node.Y};");
            }

            foreach (RoadEdge edge in scenario.Edges)
            {
                text.Append($"{edge.From.Id}-{edge.To.Id}:{edge.DistanceKm};");
            }

            return text.ToString();
        }

        private static string DescribeCatalog(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (Medicine medicine in scenario.Medicines)
            {
                text.Append($"{medicine.Code}|{medicine.GenericName}|{medicine.WeightKg}|{medicine.Price}|");
                text.Append($"{medicine.TotalStock};");
            }

            return text.ToString();
        }

        private static string DescribeOrders(SampleScenario scenario)
        {
            var text = new System.Text.StringBuilder();
            foreach (Package package in scenario.Packages)
            {
                Order order = package.Order;
                text.Append($"{package.TrackingNumber}|{order.Customer.Id}|{order.ServiceLevel}|{package.WeightKg};");
            }

            return text.ToString();
        }
    }
}
