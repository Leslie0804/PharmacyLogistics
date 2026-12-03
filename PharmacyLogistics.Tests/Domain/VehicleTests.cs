using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Tests.Domain
{
    public class VehicleTests
    {
        [Fact]
        public void Load_WithinCapacity_UpdatesCurrentLoad()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 10);

            vehicle.Load(TestEntities.CreatePackage("PL-1", 4, StorageType.Ambient));
            vehicle.Load(TestEntities.CreatePackage("PL-2", 6, StorageType.Ambient));

            Assert.Equal(2, vehicle.PackageCount);
            Assert.Equal(10, vehicle.CurrentLoadKg, precision: 6);
            Assert.Equal(0, vehicle.AvailableCapacityKg, precision: 6);
        }

        [Fact]
        public void Load_OverCapacity_ThrowsCapacityExceededException()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 5);

            Assert.Throws<CapacityExceededException>(
                () => vehicle.Load(TestEntities.CreatePackage("PL-1", 6, StorageType.Ambient)));
            Assert.Equal(0, vehicle.PackageCount);
        }

        [Fact]
        public void Load_ColdChainPackageOnStandardVehicle_ThrowsDomainValidationException()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 50);

            Assert.Throws<DomainValidationException>(
                () => vehicle.Load(TestEntities.CreatePackage("PL-1", 1, StorageType.Refrigerated)));
        }

        [Fact]
        public void Load_ColdChainPackageOnRefrigeratedVehicle_Succeeds()
        {
            Vehicle vehicle = Vehicle.CreateRefrigerated("REF-001", 50);

            vehicle.Load(TestEntities.CreatePackage("PL-1", 1, StorageType.Refrigerated));

            Assert.True(vehicle.IsRefrigerated);
            Assert.Equal(1, vehicle.PackageCount);
        }

        [Fact]
        public void Load_SamePackageTwice_ThrowsDomainValidationException()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 50);
            Package package = TestEntities.CreatePackage("PL-1", 1, StorageType.Ambient);
            vehicle.Load(package);

            Assert.Throws<DomainValidationException>(() => vehicle.Load(package));
        }

        [Fact]
        public void Unload_RestoresCapacity()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 10);
            Package package = TestEntities.CreatePackage("PL-1", 4, StorageType.Ambient);
            vehicle.Load(package);

            vehicle.Unload(package);

            Assert.Equal(0, vehicle.PackageCount);
            Assert.Equal(10, vehicle.AvailableCapacityKg, precision: 6);
        }

        [Fact]
        public void Unload_PackageNotLoaded_ThrowsDomainValidationException()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 10);
            Package package = TestEntities.CreatePackage("PL-1", 4, StorageType.Ambient);

            Assert.Throws<DomainValidationException>(() => vehicle.Unload(package));
        }

        [Fact]
        public void CanLoad_AppliesColdChainCapacityAndDuplicateRules()
        {
            Vehicle standard = Vehicle.CreateStandard("ABC-123", 10);
            Package ambient = TestEntities.CreatePackage("PL-1", 4, StorageType.Ambient);
            Package cold = TestEntities.CreatePackage("PL-2", 1, StorageType.Refrigerated);
            Package heavy = TestEntities.CreatePackage("PL-3", 7, StorageType.Ambient);

            Assert.True(standard.CanLoad(ambient));
            Assert.False(standard.CanLoad(cold));
            standard.Load(ambient);
            Assert.False(standard.CanLoad(ambient));
            Assert.False(standard.CanLoad(heavy));
            Assert.True(Vehicle.CreateRefrigerated("REF-1", 10).CanLoad(cold));
        }

        [Fact]
        public void CanLoad_NullPackage_ThrowsDomainValidationException()
        {
            Vehicle vehicle = Vehicle.CreateStandard("ABC-123", 10);

            Assert.Throws<DomainValidationException>(() => vehicle.CanLoad(null!));
        }
    }
}
