using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Pedido despachado: su paquete y el vehículo en el que se cargó.</summary>
    public sealed class DispatchRecord
    {
        public DispatchRecord(Package package, Vehicle vehicle)
        {
            Package = package ?? throw new ArgumentNullException(nameof(package), "El despacho necesita un paquete.");
            Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle), "El despacho necesita un vehículo.");
        }

        public Package Package { get; }

        public Vehicle Vehicle { get; }

        public Order Order => Package.Order;
    }
}
