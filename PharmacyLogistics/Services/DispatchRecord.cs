using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Pedido despachado: su paquete y el vehículo en el que se cargó.</summary>
    public sealed class DispatchRecord
    {
        /// <summary>Registra qué paquete se cargó en qué vehículo. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="ArgumentNullException">Si el paquete o el vehículo son nulos.</exception>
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
