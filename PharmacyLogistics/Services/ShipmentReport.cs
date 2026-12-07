using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.Domain;

namespace PharmacyLogistics.Services
{
    /// <summary>Resultado de buscar un envío por su número de guía: el paquete y en qué etapa está.</summary>
    public sealed class ShipmentReport
    {
        private readonly Vehicle? vehicle;

        private ShipmentReport(Package package, ShipmentStatus status, Vehicle? vehicle)
        {
            Package = package ?? throw new ArgumentNullException(nameof(package), "El reporte necesita el paquete.");
            Status = status;
            this.vehicle = vehicle;
        }

        public Package Package { get; }

        public ShipmentStatus Status { get; }

        public Order Order => Package.Order;

        /// <summary>Envío que todavía no se despacha (en recepción o en cola).</summary>
        public static ShipmentReport Waiting(Package package, ShipmentStatus status) => new(package, status, null);

        /// <summary>Envío ya cargado en un vehículo.</summary>
        public static ShipmentReport Dispatched(Package package, Vehicle vehicle) =>
            new(package, ShipmentStatus.Dispatched,
                vehicle ?? throw new ArgumentNullException(
                    nameof(vehicle), "Un envío despachado necesita su vehículo."));

        /// <summary>Devuelve el vehículo si el envío ya se despachó. Tiempo O(1), espacio O(1).</summary>
        public bool TryGetVehicle([MaybeNullWhen(false)] out Vehicle assignedVehicle)
        {
            assignedVehicle = vehicle;
            return assignedVehicle is not null;
        }
    }
}
