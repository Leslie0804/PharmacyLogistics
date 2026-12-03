namespace PharmacyLogistics.DataStructures
{
    /// <summary>Vecino de un vértice en un grafo ponderado y el peso de la arista que los une.</summary>
    /// <typeparam name="TVertex">Tipo de los vértices.</typeparam>
    public readonly struct WeightedNeighbor<TVertex>
    {
        public WeightedNeighbor(TVertex vertex, double weight)
        {
            Vertex = vertex;
            Weight = weight;
        }

        public TVertex Vertex { get; }

        public double Weight { get; }
    }
}
