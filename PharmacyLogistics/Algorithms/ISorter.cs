namespace PharmacyLogistics.Algorithms
{
    /// <summary>
    /// Contrato de un algoritmo de ordenamiento en sitio que cuenta sus operaciones para los benchmarks.
    /// Implementación prevista: QuickSort con mediana de tres (Fase 6).
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos a ordenar.</typeparam>
    public interface ISorter<T>
    {
        /// <summary>Comparaciones realizadas en la última llamada a <see cref="Sort"/>.</summary>
        long Comparisons { get; }

        /// <summary>Intercambios realizados en la última llamada a <see cref="Sort"/>.</summary>
        long Swaps { get; }

        /// <summary>
        /// Ordena el arreglo de menor a mayor según el comparador. QuickSort: tiempo O(n log n) promedio,
        /// O(n²) peor caso; espacio O(log n) por la recursión sobre la partición menor.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si el arreglo o el comparador son nulos.</exception>
        void Sort(T[] items, IComparer<T> comparer);
    }
}
