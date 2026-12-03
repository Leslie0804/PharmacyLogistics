namespace PharmacyLogistics.Domain
{
    /// <summary>Renglón de un pedido: un medicamento y la cantidad solicitada.</summary>
    public sealed class OrderLine
    {
        public OrderLine(Medicine medicine, int quantity)
        {
            Medicine = DomainValidationException.RequireNotNull(medicine, "medicamento del renglón");
            Quantity = (int)DomainValidationException.RequirePositive(quantity, "cantidad del renglón");
        }

        public Medicine Medicine { get; }

        public int Quantity { get; }

        public StorageType StorageType => Medicine.StorageType;

        public double WeightKg => Medicine.WeightKg * Quantity;
    }
}
