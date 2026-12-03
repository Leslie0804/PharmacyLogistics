using System.Diagnostics.CodeAnalysis;
using PharmacyLogistics.DataStructures;

namespace PharmacyLogistics.Domain
{
    /// <summary>
    /// Medicamento del catálogo con sus lotes. Los lotes se guardan en una secuencia enlazada propia
    /// (memoria dinámica): cada alta crea un nodo y cada baja lo libera.
    /// </summary>
    public sealed class Medicine
    {
        private readonly LinkedSequence<Batch> batches = new();

        public required string Code
        {
            get;
            init => field = DomainValidationException.RequireText(value, "clave del medicamento");
        }

        public required string GenericName
        {
            get;
            init => field = DomainValidationException.RequireText(value, "nombre genérico del medicamento");
        }

        public required StorageType StorageType
        {
            get;
            init => field = DomainValidationException.RequireDefined(value, "tipo de almacenamiento");
        }

        public required double WeightKg
        {
            get;
            init => field = DomainValidationException.RequirePositive(value, "peso del medicamento");
        }

        public required decimal Price
        {
            get;
            init => field = DomainValidationException.RequirePositive(value, "precio del medicamento");
        }

        /// <summary>Número de lotes registrados. Tiempo O(1), espacio O(1).</summary>
        public int BatchCount => batches.Count;

        /// <summary>Existencia total sumando todos los lotes. Tiempo O(b), espacio O(b), b = lotes.</summary>
        public int TotalStock
        {
            get
            {
                int total = 0;
                foreach (Batch batch in batches.ToArray())
                {
                    total += batch.Quantity;
                }

                return total;
            }
        }

        private string BatchesSubject => $"lotes del medicamento {Code}";

        /// <summary>Registra un lote nuevo. Tiempo O(b), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el lote es nulo o su número ya existe.</exception>
        public void AddBatch(Batch batch)
        {
            DomainValidationException.RequireNotNull(batch, "lote");
            if (TryFindBatch(batch.BatchNumber, out _))
            {
                throw new DomainValidationException(BatchesSubject, $"ya existe el lote {batch.BatchNumber}");
            }

            batches.Add(batch);
        }

        /// <summary>Da de baja un lote por su número. Tiempo O(b), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el lote no existe.</exception>
        public void RemoveBatch(string batchNumber)
        {
            if (!TryFindBatch(batchNumber, out Batch? batch))
            {
                throw new DomainValidationException(BatchesSubject, $"no existe el lote {batchNumber}");
            }

            batches.Remove(batch);
        }

        /// <summary>Copia de los lotes en orden de alta. Tiempo O(b), espacio O(b).</summary>
        public Batch[] GetBatches() => batches.ToArray();

        private bool TryFindBatch(string batchNumber, [MaybeNullWhen(false)] out Batch batch)
        {
            return batches.TryFind(candidate => candidate.BatchNumber == batchNumber, out batch);
        }
    }
}
