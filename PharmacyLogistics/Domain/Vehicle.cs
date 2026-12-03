using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Vehículo de la flota. Su carga se guarda en una secuencia enlazada propia (memoria dinámica)
    /// y nunca puede superar la capacidad en kg.
    /// </summary>
    public sealed class Vehicle
    {
        private readonly LinkedSequence<Package> load = new();

        // Constructor privado: los vehículos se crean con CreateStandard o CreateRefrigerated,
        // así el tipo queda explícito sin recibir un argumento booleano.
        private Vehicle(string plate, double capacityKg)
        {
            Plate = DomainRules.RequireText(plate, "placa del vehículo");
            CapacityKg = DomainRules.RequirePositive(capacityKg, "capacidad del vehículo");
        }

        public string Plate { get; }

        public double CapacityKg { get; }

        public bool IsRefrigerated { get; private init; }

        public double CurrentLoadKg { get; private set; }

        public double AvailableCapacityKg => CapacityKg - CurrentLoadKg;

        public int PackageCount => load.Count;

        /// <summary>Crea un vehículo sin refrigeración. Tiempo O(1), espacio O(1).</summary>
        public static Vehicle CreateStandard(string plate, double capacityKg) => new(plate, capacityKg);

        /// <summary>Crea un vehículo refrigerado, apto para la cadena de frío. Tiempo O(1), espacio O(1).</summary>
        public static Vehicle CreateRefrigerated(string plate, double capacityKg)
        {
            return new Vehicle(plate, capacityKg) { IsRefrigerated = true };
        }

        /// <summary>Carga un paquete. Tiempo O(p), espacio O(1), p = paquetes cargados.</summary>
        /// <exception cref="DomainValidationException">
        /// Si ya está cargado o requiere cadena de frío y el vehículo no es refrigerado.
        /// </exception>
        /// <exception cref="CapacityExceededException">Si el peso supera la capacidad disponible.</exception>
        public void Load(Package package)
        {
            EnsureCanLoad(DomainRules.RequireNotNull(package, "paquete a cargar"));
            load.Add(package);
            CurrentLoadKg += package.WeightKg;
        }

        /// <summary>Descarga un paquete. Tiempo O(p), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el paquete no está cargado en este vehículo.</exception>
        public void Unload(Package package)
        {
            DomainRules.RequireNotNull(package, "paquete a descargar");
            if (!load.TryRemove(package))
            {
                throw new DomainValidationException(
                    LoadSubject, $"el paquete {package.TrackingNumber} no está cargado");
            }

            CurrentLoadKg -= package.WeightKg;
        }

        /// <summary>
        /// Indica si el paquete puede cargarse sin violar RN-01 (cadena de frío), RN-02 (capacidad) ni RN-03
        /// (paquete repetido). Tiempo O(p), espacio O(1).
        /// </summary>
        public bool CanLoad(Package package)
        {
            DomainRules.RequireNotNull(package, "paquete a evaluar");
            bool meetsColdChain = !package.RequiresColdChain || IsRefrigerated;
            return meetsColdChain && package.WeightKg <= AvailableCapacityKg && !load.Contains(package);
        }

        /// <summary>Copia de los paquetes cargados en orden de carga. Tiempo O(p), espacio O(p).</summary>
        public Package[] GetLoad() => load.ToArray();

        private string LoadSubject => $"carga del vehículo {Plate}";

        private void EnsureCanLoad(Package package)
        {
            if (load.Contains(package))
            {
                throw new DomainValidationException(
                    LoadSubject, $"el paquete {package.TrackingNumber} ya está cargado");
            }

            if (package.RequiresColdChain && !IsRefrigerated)
            {
                throw new DomainValidationException(
                    LoadSubject, "el paquete requiere cadena de frío y el vehículo no es refrigerado");
            }

            if (package.WeightKg > AvailableCapacityKg)
            {
                throw new CapacityExceededException(Plate, package.WeightKg, AvailableCapacityKg);
            }
        }
    }
}
