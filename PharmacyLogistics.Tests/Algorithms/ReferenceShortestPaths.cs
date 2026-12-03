namespace PharmacyLogistics.Tests.Algorithms
{
    /// <summary>
    /// Dijkstra de referencia O(V²) sobre una matriz de pesos (0 = sin arista), independiente del código de
    /// producción: sin heap y sin listas de adyacencia. Solo sirve para comparar resultados en las pruebas.
    /// </summary>
    internal static class ReferenceShortestPaths
    {
        public static double[] Distances(double[,] weights, int source)
        {
            int count = weights.GetLength(0);
            var distances = new double[count];
            Array.Fill(distances, double.PositiveInfinity);
            var settled = new bool[count];
            distances[source] = 0;
            for (int round = 0; round < count; round++)
            {
                int nearest = FindNearestPending(distances, settled);
                if (nearest < 0)
                {
                    break;
                }

                settled[nearest] = true;
                for (int vertex = 0; vertex < count; vertex++)
                {
                    if (weights[nearest, vertex] > 0)
                    {
                        distances[vertex] = Math.Min(distances[vertex], distances[nearest] + weights[nearest, vertex]);
                    }
                }
            }

            return distances;
        }

        private static int FindNearestPending(double[] distances, bool[] settled)
        {
            int nearest = -1;
            for (int vertex = 0; vertex < distances.Length; vertex++)
            {
                bool isCloser = nearest < 0 || distances[vertex] < distances[nearest];
                if (!settled[vertex] && !double.IsPositiveInfinity(distances[vertex]) && isCloser)
                {
                    nearest = vertex;
                }
            }

            return nearest;
        }
    }
}
