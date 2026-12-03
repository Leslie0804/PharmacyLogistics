using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics
{
    public partial class MainForm : Form
    {
        // Se genera una sola vez al abrir el programa; las pestañas de las fases 3 a 5 lo reutilizan.
        private readonly SampleScenario scenario;

        public MainForm()
        {
            InitializeComponent();
            scenario = new SampleScenarioGenerator().Generate();
            ShowScenarioSummary();
        }

        private void ShowScenarioSummary()
        {
            lblScenarioSummary.Text =
                $"Datos de ejemplo (semilla {SampleScenarioGenerator.Seed}): " +
                $"{scenario.NodeCount} nodos, {scenario.EdgeCount} tramos, " +
                $"{scenario.MedicineCount} medicamentos " +
                $"({scenario.CountMedicines(StorageType.Ambient)} ambiente, " +
                $"{scenario.CountMedicines(StorageType.Refrigerated)} refrigerados, " +
                $"{scenario.CountMedicines(StorageType.Controlled)} controlados), " +
                $"{scenario.CustomerCount} clientes, {scenario.OrderCount} pedidos, " +
                $"{scenario.PackageCount} paquetes, {scenario.VehicleCount} vehículos.";
        }
    }
}
