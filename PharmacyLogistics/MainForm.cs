using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;

namespace PharmacyLogistics
{
    public partial class MainForm : Form
    {
        // Se genera una sola vez al abrir el programa; las pestañas de las fases 3 a 5 lo reutilizan.
        private readonly SampleScenario scenario;
        private readonly DispatchService dispatchService;
        private readonly MedicineCatalog catalog;
        private readonly OrderDraft orderDraft = new();

        public MainForm()
        {
            InitializeComponent();
            scenario = new SampleScenarioGenerator().Generate();
            dispatchService = new DispatchService(scenario);
            catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            ShowScenarioSummary();
            PrepareCatalogTab();
            cmbCustomer.Items.AddRange(scenario.Customers);
            cmbCustomer.SelectedIndex = 0;
            RefreshCatalogView();
            RefreshDispatchView();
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

        // Único punto con try/catch: ejecuta la acción, refresca la vista y muestra el resultado. Los rechazos de
        // negocio se muestran como aviso en español; no detienen el programa.
        private void RunUserAction(Func<string> action, Action refreshView, Label statusLabel)
        {
            try
            {
                string message = action();
                refreshView();
                statusLabel.Text = message;
            }
            catch (Exception exception)
                when (exception is DispatchException or CatalogException or DomainValidationException)
            {
                statusLabel.Text = exception.Message;
                MessageBox.Show(this, exception.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Para acciones que solo consultan: no hay nada que refrescar.
        private static void KeepCurrentView()
        {
        }

        // ================= Pestaña "Pedidos y Despacho" =================

        private void btnAddLine_Click(object? sender, EventArgs e) => RunDispatchAction(AddDraftLine);

        private void btnRemoveLine_Click(object? sender, EventArgs e) => RunDispatchAction(RemoveDraftLine);

        private void btnRegisterOrder_Click(object? sender, EventArgs e) => RunDispatchAction(RegisterOrder);

        private void btnClassifyReceived_Click(object? sender, EventArgs e) => RunDispatchAction(ClassifyReceived);

        private void btnDispatchNext_Click(object? sender, EventArgs e) => RunDispatchAction(DispatchNext);

        private void btnUndoLast_Click(object? sender, EventArgs e) => RunDispatchAction(UndoLast);

        private void cmbCustomer_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Customer customer)
            {
                e.Value = $"{customer.Id} — {customer.Name}";
            }
        }

        private void cmbMedicine_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Medicine medicine)
            {
                e.Value = $"{medicine.Code} — {medicine.GenericName} ({Describe(medicine.StorageType)})";
            }
        }

        private void RunDispatchAction(Func<string> action) =>
            RunUserAction(action, RefreshDispatchView, lblDispatchStatus);

        private string AddDraftLine()
        {
            orderDraft.AddLine((Medicine)cmbMedicine.SelectedItem!, (int)nudQuantity.Value);
            return "Renglón agregado al pedido en captura.";
        }

        private string RemoveDraftLine()
        {
            if (dgvOrderLines.CurrentRow?.Cells[colLineCode.Index].Value is not string medicineCode)
            {
                throw new DispatchException("quitar el renglón", "selecciona un renglón de la lista");
            }

            orderDraft.RemoveLine(medicineCode);
            return $"Renglón {medicineCode} quitado.";
        }

        private string RegisterOrder()
        {
            ServiceLevel serviceLevel = rdbExpress.Checked ? ServiceLevel.Express : ServiceLevel.Standard;
            Order order = dispatchService.RegisterOrder((Customer)cmbCustomer.SelectedItem!, serviceLevel, orderDraft);
            orderDraft.Clear();
            return $"Pedido {order.Id} registrado en el buffer de recepción ({Describe(order.DispatchPriority)}).";
        }

        private string ClassifyReceived()
        {
            int classified = dispatchService.ClassifyReceived();
            return $"Se clasificaron {classified} pedido(s): pasaron del buffer a la cola de prioridad.";
        }

        private string DispatchNext()
        {
            DispatchRecord record = dispatchService.DispatchNext();
            return $"Pedido {record.Order.Id} ({Describe(record.Package.Urgency)}) despachado en el vehículo " +
                   $"{record.Vehicle.Plate} con la guía {record.Package.TrackingNumber}.";
        }

        private string UndoLast() => $"Se revirtió: {dispatchService.UndoLast()}.";

        private void RefreshDispatchView()
        {
            FillOrderLines();
            FillReceived();
            FillPending();
            FillDispatched();
            FillAuditLog();
            btnUndoLast.Enabled = dispatchService.AuditLogCount > 0;
        }

        private void FillOrderLines()
        {
            dgvOrderLines.Rows.Clear();
            foreach (OrderLine line in orderDraft.GetLines())
            {
                dgvOrderLines.Rows.Add(line.Medicine.Code, line.Medicine.GenericName, line.Quantity);
            }
        }

        private void FillReceived()
        {
            dgvReceived.Rows.Clear();
            foreach (Order order in dispatchService.GetReceived())
            {
                dgvReceived.Rows.Add(order.Id, order.Customer.Name, Describe(order.ServiceLevel),
                    Describe(order.DispatchPriority), order.ArrivalSequence);
            }

            grpReceived.Text = $"Recibidos (FIFO): {dispatchService.ReceivedCount}";
        }

        private void FillPending()
        {
            dgvPending.Rows.Clear();
            Order[] pending = dispatchService.GetPending();
            for (int position = 0; position < pending.Length; position++)
            {
                Order order = pending[position];
                dgvPending.Rows.Add(position + 1, order.Id, order.Customer.Name, Describe(order.DispatchPriority),
                    order.ArrivalSequence, order.TotalWeightKg.ToString("0.00"), order.RequiresColdChain ? "Sí" : "No");
            }

            grpPending.Text = $"Cola de despacho (por prioridad): {pending.Length}";
        }

        private void FillDispatched()
        {
            dgvDispatched.Rows.Clear();
            foreach (DispatchRecord record in dispatchService.GetDispatched())
            {
                dgvDispatched.Rows.Add(record.Order.Id, record.Package.TrackingNumber,
                    Describe(record.Package.Urgency), record.Vehicle.Plate, record.Package.WeightKg.ToString("0.00"));
            }

            grpDispatched.Text = $"Despachados: {dispatchService.DispatchedCount}";
        }

        // La pila se muestra de la cima al fondo: la operación más reciente queda arriba con el número mayor.
        private void FillAuditLog()
        {
            dgvAuditLog.Rows.Clear();
            string[] descriptions = dispatchService.GetAuditLog();
            for (int index = 0; index < descriptions.Length; index++)
            {
                dgvAuditLog.Rows.Add(descriptions.Length - index, descriptions[index]);
            }
        }

        // ================= Pestaña "Catálogo y Búsqueda" =================

        private void btnSearchTracking_Click(object? sender, EventArgs e) =>
            RunUserAction(SearchShipment, KeepCurrentView, lblTrackingResult);

        private void btnSearchMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(SearchMedicineByCode, KeepCurrentView, lblCatalogInfo);

        private void btnAddMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(RegisterMedicine, RefreshCatalogView, lblCatalogInfo);

        private void btnRemoveMedicine_Click(object? sender, EventArgs e) =>
            RunUserAction(RemoveSelectedMedicine, RefreshCatalogView, lblCatalogInfo);

        private void dgvCatalog_SelectionChanged(object? sender, EventArgs e) => ShowSelectedBatches();

        private void cmbStorageType_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is StorageType storageType)
            {
                e.Value = Describe(storageType);
            }
        }

        private void PrepareCatalogTab()
        {
            cmbStorageType.Items.AddRange(
                new object[] { StorageType.Ambient, StorageType.Refrigerated, StorageType.Controlled });
            cmbStorageType.SelectedIndex = 0;
            dtpExpiration.Value = SampleScenarioGenerator.ReferenceDate.AddDays(365).ToDateTime(TimeOnly.MinValue);
        }

        private string SearchShipment()
        {
            ShipmentReport report = dispatchService.TrackShipment(txtTrackingNumber.Text);
            Package package = report.Package;
            return $"{package.TrackingNumber}: pedido {report.Order.Id} de {report.Order.Customer.Name}, destino " +
                   $"{package.Destination.Name} (CP {package.PostalCode}), {package.WeightKg:0.00} kg, " +
                   $"prioridad {Describe(package.Urgency)}. Estado: {Describe(report)}.";
        }

        private string SearchMedicineByCode()
        {
            Medicine medicine = catalog.FindByCode(txtMedicineCode.Text);
            SelectCatalogRow(medicine.Code);
            return $"{medicine.Code}: {medicine.GenericName} — {Describe(medicine.StorageType)}, " +
                   $"{medicine.TotalStock} piezas en {medicine.BatchCount} lote(s).";
        }

        private string RegisterMedicine()
        {
            Medicine medicine = catalog.Register(new MedicineRegistration
            {
                GenericName = txtMedicineName.Text.Trim(),
                StorageType = (StorageType)cmbStorageType.SelectedItem!,
                WeightKg = (double)nudWeightKg.Value,
                Price = nudPrice.Value,
                BatchExpirationDate = DateOnly.FromDateTime(dtpExpiration.Value),
                BatchQuantity = (int)nudBatchQuantity.Value
            });
            txtMedicineName.Clear();
            return $"Alta de {medicine.Code}: {medicine.GenericName}.";
        }

        private string RemoveSelectedMedicine()
        {
            if (dgvCatalog.CurrentRow?.Cells[colCatalogCode.Index].Value is not string medicineCode)
            {
                throw new CatalogException("dar de baja el medicamento", "selecciona un medicamento del catálogo");
            }

            Medicine removed = catalog.Remove(medicineCode);
            return $"Baja de {removed.Code}: {removed.GenericName}. Los pedidos que ya lo tienen lo conservan.";
        }

        // Actualiza la tabla del catálogo y el combo de medicamentos de la pestaña de pedidos.
        private void RefreshCatalogView()
        {
            Medicine[] alphabetical = catalog.GetAlphabetical();
            dgvCatalog.Rows.Clear();
            foreach (Medicine medicine in alphabetical)
            {
                dgvCatalog.Rows.Add(medicine.Code, medicine.GenericName, Describe(medicine.StorageType),
                    medicine.WeightKg.ToString("0.00"), medicine.Price.ToString("0.00"), medicine.TotalStock);
            }

            cmbMedicine.Items.Clear();
            cmbMedicine.Items.AddRange(alphabetical);
            cmbMedicine.SelectedIndex = alphabetical.Length > 0 ? 0 : -1;
            grpCatalog.Text = $"Catálogo (recorrido in-order del ABB): {catalog.Count} medicamentos · " +
                              $"altura del ABB {catalog.TreeHeight} · tabla hash de {catalog.HashCapacity} cubetas";
        }

        private void SelectCatalogRow(string medicineCode)
        {
            foreach (DataGridViewRow row in dgvCatalog.Rows)
            {
                if (row.Cells[colCatalogCode.Index].Value is string code && code == medicineCode)
                {
                    dgvCatalog.CurrentCell = row.Cells[colCatalogCode.Index];
                    return;
                }
            }
        }

        private void ShowSelectedBatches()
        {
            dgvBatches.Rows.Clear();
            if (dgvCatalog.CurrentRow?.Cells[colCatalogCode.Index].Value is not string medicineCode
                || !catalog.TryFindByCode(medicineCode, out Medicine? medicine))
            {
                grpMedicineDetail.Text = "Lotes del medicamento";
                return;
            }

            foreach (Batch batch in medicine.GetBatches())
            {
                dgvBatches.Rows.Add(batch.BatchNumber, batch.ExpirationDate.ToString("dd/MM/yyyy"), batch.Quantity);
            }

            grpMedicineDetail.Text = $"Lotes de {medicine.Code} — {medicine.GenericName}";
        }

        // ================= Textos en español para la interfaz =================

        private static string Describe(DispatchPriority priority) => priority switch
        {
            DispatchPriority.Express => "Express",
            DispatchPriority.Controlled => "Controlado",
            DispatchPriority.Refrigerated => "Refrigerado",
            _ => "Estándar"
        };

        private static string Describe(StorageType storageType) => storageType switch
        {
            StorageType.Refrigerated => "Refrigerado",
            StorageType.Controlled => "Controlado",
            _ => "Ambiente"
        };

        private static string Describe(ServiceLevel serviceLevel) =>
            serviceLevel == ServiceLevel.Express ? "Express" : "Estándar";

        private static string Describe(ShipmentReport report)
        {
            if (report.TryGetVehicle(out Vehicle? vehicle))
            {
                return $"despachado en el vehículo {vehicle.Plate}";
            }

            return report.Status == ShipmentStatus.InReception
                ? "en recepción (falta clasificarlo)"
                : "en la cola de despacho";
        }
    }
}
