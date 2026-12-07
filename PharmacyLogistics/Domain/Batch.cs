namespace PharmacyLogistics.Domain
{
    /// <summary>Lote de un medicamento: unidades con la misma fecha de caducidad.</summary>
    public sealed class Batch
    {
        /// <summary>Crea un lote con número, caducidad y cantidad. Tiempo O(1), espacio O(1).</summary>
        /// <exception cref="DomainValidationException">Si el número está vacío o la cantidad no es positiva.
        /// </exception>
        public Batch(string batchNumber, DateOnly expirationDate, int quantity)
        {
            BatchNumber = DomainRules.RequireText(batchNumber, "número de lote");
            ExpirationDate = expirationDate;
            Quantity = (int)DomainRules.RequirePositive(quantity, "cantidad del lote");
        }

        public string BatchNumber { get; }

        public DateOnly ExpirationDate { get; }

        public int Quantity { get; }

        /// <summary>
        /// Indica si el lote ya caducó en la fecha dada (sigue vigente durante su día de caducidad).
        /// Tiempo O(1), espacio O(1).
        /// </summary>
        public bool IsExpiredOn(DateOnly date) => date > ExpirationDate;
    }
}
