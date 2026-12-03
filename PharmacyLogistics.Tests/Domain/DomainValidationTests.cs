using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    public class DomainValidationTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Medicine_NonPositiveOrInvalidWeight_Throws(double weightKg)
        {
            Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", StorageType.Ambient, weightKg));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Medicine_BlankCode_Throws(string code)
        {
            Assert.Throws<DomainValidationException>(() => TestEntities.CreateMedicine(code, StorageType.Ambient));
        }

        [Fact]
        public void Medicine_UndefinedStorageType_Throws()
        {
            Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", (StorageType)99));
        }

        [Theory]
        [InlineData("123")]
        [InlineData("12a45")]
        [InlineData("123456")]
        public void DistributionNode_InvalidPostalCode_Throws(string postalCode)
        {
            Assert.Throws<DomainValidationException>(() => new DistributionNode
            {
                Id = "DOM-01",
                Name = "Domicilio",
                NodeType = NodeType.DeliveryAddress,
                PostalCode = postalCode,
                X = 0,
                Y = 0
            });
        }

        [Fact]
        public void RoadEdge_SameNodeAtBothEnds_Throws()
        {
            DistributionNode node = TestEntities.CreateDeliveryNode();

            Assert.Throws<DomainValidationException>(() => new RoadEdge(node, node, 5));
        }

        [Fact]
        public void RoadEdge_NonPositiveDistance_Throws()
        {
            DistributionNode from = TestEntities.CreateDeliveryNode("DOM-01");
            DistributionNode to = TestEntities.CreateDeliveryNode("DOM-02");

            Assert.Throws<DomainValidationException>(() => new RoadEdge(from, to, 0));
        }

        [Fact]
        public void Customer_WithNonDeliveryNode_Throws()
        {
            DistributionNode warehouse = TestEntities.CreateNode("ALM-00", NodeType.CentralWarehouse);

            Assert.Throws<DomainValidationException>(() => new Customer("CLI-01", "Cliente", warehouse));
        }

        [Fact]
        public void Customer_NullDeliveryNode_Throws()
        {
            Assert.Throws<DomainValidationException>(() => new Customer("CLI-01", "Cliente", null!));
        }

        [Fact]
        public void Batch_ZeroQuantity_Throws()
        {
            Assert.Throws<DomainValidationException>(() => new Batch("L-01", new DateOnly(2027, 1, 1), 0));
        }

        [Fact]
        public void Order_ZeroArrivalSequence_Throws()
        {
            Assert.Throws<DomainValidationException>(() => new Order
            {
                Id = "PED-01",
                Customer = TestEntities.CreateCustomer(),
                ServiceLevel = ServiceLevel.Standard,
                ArrivalSequence = 0
            });
        }

        [Fact]
        public void Vehicle_NonPositiveCapacity_Throws()
        {
            Assert.Throws<DomainValidationException>(() => Vehicle.CreateStandard("ABC-123", 0));
        }

        [Fact]
        public void Exception_MessageIncludesSubjectAndReason()
        {
            var exception = Assert.Throws<DomainValidationException>(
                () => TestEntities.CreateMedicine("MED-001", StorageType.Ambient, -1));

            Assert.Contains("peso del medicamento", exception.Message);
            Assert.Contains("mayor que cero", exception.Message);
        }
    }
}
