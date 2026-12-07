namespace PharmacyLogistics.UI
{
    /// <summary>Todo lo que necesita <see cref="ComplexityChartPanel"/> para dibujar una gráfica.</summary>
    public sealed class ChartDefinition
    {
        private readonly ChartSeries[] series = [];

        public required string Title { get; init; }

        public required string XAxisTitle { get; init; }

        public required string YAxisTitle { get; init; }

        public required ChartScale YScale { get; init; }

        public required ChartSeries[] Series
        {
            get => (ChartSeries[])series.Clone();
            init => series = (ChartSeries[])(value ?? throw new ArgumentNullException(
                nameof(value), "La gráfica necesita sus series.")).Clone();
        }

        public int SeriesCount => series.Length;

        public ChartSeries SeriesAt(int index) => series[index];
    }
}
