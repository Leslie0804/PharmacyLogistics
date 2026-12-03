namespace PharmacyLogistics.DataStructures
{
    /// <summary>
    /// Se lanza al recibir un elemento en un buffer de capacidad fija que ya está lleno.
    /// </summary>
    public sealed class BufferFullException : Exception
    {
        public BufferFullException(int capacity)
            : base($"No se pudo recibir el elemento porque el buffer estático alcanzó su capacidad máxima " +
                   $"de {capacity} elementos.")
        {
            Capacity = capacity;
        }

        /// <summary>Capacidad máxima del buffer.</summary>
        public int Capacity { get; }
    }
}
