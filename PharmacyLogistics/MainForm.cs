using PharmacyLogistics.Algorithms;
using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using PharmacyLogistics.UI;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    public partial class MainForm : Form
    {
        private const string SelectRoadHint =
            "Clic en un tramo del mapa para seleccionarlo. Clic izq./der. en un nodo: origen/destino.";

        // Se genera una sola vez al abrir el programa; las pestañas de las fases 3 a 5 lo reutilizan.
        private readonly SampleScenario scenario;
        private readonly DispatchService dispatchService;
        private readonly MedicineCatalog catalog;
        private readonly RoutingService routingService;
        private readonly OrderDraft orderDraft = new();

        // Estado de la pestaña "Rutas": nulos mientras no haya ruta calculada, tramo elegido o animación en curso.
        private RoutePlan? currentPlan;
        private RoadEdge? selectedRoad;
        private CancellationTokenSource? animationCancellation;

        public MainForm()
        {
            InitializeComponent();
            scenario = new SampleScenarioGenerator().Generate();
            dispatchService = new DispatchService(scenario);
            catalog = new MedicineCatalog(scenario.Medicines, SampleScenarioGenerator.ReferenceDate);
            routingService = new RoutingService(scenario);
            ShowScenarioSummary();
            PrepareCatalogTab();
            PrepareRoutesTab();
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
                when (exception is DispatchException or CatalogException or RouteException
                      or DomainValidationException)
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

        // ================= Pestaña "Rutas" =================

        private void btnCalculateRoute_Click(object? sender, EventArgs e) => RunRouteAction(CalculateRoute);

        private void btnCloseRoad_Click(object? sender, EventArgs e) => RunRouteAction(CloseSelectedRoad);

        private void btnReopenRoad_Click(object? sender, EventArgs e) => RunRouteAction(ReopenSelectedRoad);

        private void btnReopenAllRoads_Click(object? sender, EventArgs e) => RunRouteAction(ReopenAllRoads);

        // "async void" solo se usa aquí, en el manejador de evento, como exige WinForms.
        private async void btnAnimateTrace_Click(object? sender, EventArgs e) => await AnimateTraceAsync();

        private void btnCancelAnimation_Click(object? sender, EventArgs e) => animationCancellation?.Cancel();

        private void cmbRouteNode_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DistributionNode node)
            {
                e.Value = Describe(node);
            }
        }

        private void pnlNetworkMap_NodeClicked(object? sender, NodeClickedEventArgs e)
        {
            ComboBox target = e.Button == MouseButtons.Right ? cmbDestination : cmbOrigin;
            target.SelectedItem = e.Node;
        }

        private void pnlNetworkMap_RoadClicked(object? sender, RoadClickedEventArgs e)
        {
            selectedRoad = e.Road;
            pnlNetworkMap.SelectRoad(e.Road);
            lblSelectedRoad.Text = $"Tramo seleccionado: {Describe(e.Road)}";
            btnCloseRoad.Enabled = animationCancellation is null;
        }

        // Si se cierra la ventana durante la animación, se cancela; la animación termina sin tocar controles.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            animationCancellation?.Cancel();
            base.OnFormClosing(e);
        }

        private void RunRouteAction(Func<string> action) =>
            RunUserAction(action, RefreshRouteView, lblRouteSummary);

        private void PrepareRoutesTab()
        {
            DistributionNode[] nodes = routingService.GetNodes();
            cmbOrigin.Items.AddRange(nodes);
            cmbDestination.Items.AddRange(nodes);
            cmbOrigin.SelectedIndex = 0;
            cmbDestination.SelectedIndex = nodes.Length - 1;
            pnlNetworkMap.ShowNetwork(nodes, routingService.GetRoads());
        }

        private string CalculateRoute()
        {
            var origin = (DistributionNode)cmbOrigin.SelectedItem!;
            var destination = (DistributionNode)cmbDestination.SelectedItem!;
            currentPlan = routingService.PlanRoute(origin.Id, destination.Id);
            return DescribePlan(currentPlan);
        }

        private string CloseSelectedRoad()
        {
            if (selectedRoad is null)
            {
                throw new RouteException("cerrar el tramo", "selecciona un tramo haciendo clic en el mapa");
            }

            RoadEdge closed = routingService.CloseRoad(selectedRoad.From.Id, selectedRoad.To.Id);
            return $"Tramo {Describe(closed)} cerrado en ambos sentidos. {RecalculateCurrentRoute()}";
        }

        private string ReopenSelectedRoad()
        {
            if (dgvClosedRoads.CurrentRow?.Tag is not RoadEdge road)
            {
                throw new RouteException("reabrir el tramo", "selecciona un tramo de la lista de tramos cerrados");
            }

            routingService.ReopenRoad(road.From.Id, road.To.Id);
            return $"Tramo {Describe(road)} reabierto. {RecalculateCurrentRoute()}";
        }

        private string ReopenAllRoads()
        {
            int reopened = routingService.ReopenAllRoads();
            return $"Se reabrieron {reopened} tramo(s). {RecalculateCurrentRoute()}";
        }

        // Si ya hay una ruta en pantalla, se recalcula con los tramos abiertos actuales para ver el efecto.
        private string RecalculateCurrentRoute()
        {
            if (currentPlan is null)
            {
                return string.Empty;
            }

            currentPlan = routingService.PlanRoute(currentPlan.Origin.Id, currentPlan.Destination.Id);
            return DescribePlan(currentPlan);
        }

        private static string DescribePlan(RoutePlan plan)
        {
            if (!plan.IsReachable)
            {
                return $"Sin ruta disponible hacia el destino {plan.Destination.Id}: " +
                       $"todos los caminos desde {plan.Origin.Id} están cerrados.";
            }

            return $"Ruta {plan.Origin.Id} → {plan.Destination.Id}: {plan.TotalKm:0.0} km en " +
                   $"{plan.GetLegs().Length} tramo(s), ≈ {plan.EstimatedMinutes:0} min " +
                   $"(*[SUPUESTO] {RoutingService.AverageSpeedKmPerHour:0} km/h).";
        }

        private void RefreshRouteView()
        {
            FillClosedRoads();
            ClearSelectedRoad();
            pnlNetworkMap.ClearTraceMarks();
            if (currentPlan is null)
            {
                return;
            }

            pnlNetworkMap.ShowRoute(currentPlan.GetNodes());
            pnlNetworkMap.ShowEndpoints(currentPlan.Origin, currentPlan.Destination);
            FillRouteSheet(currentPlan);
            FillTrace(currentPlan);
            btnAnimateTrace.Enabled = true;
        }

        private void ClearSelectedRoad()
        {
            selectedRoad = null;
            pnlNetworkMap.ClearRoadSelection();
            btnCloseRoad.Enabled = false;
            lblSelectedRoad.Text = SelectRoadHint;
        }

        private void FillClosedRoads()
        {
            RoadEdge[] closedRoads = routingService.GetClosedRoads();
            dgvClosedRoads.Rows.Clear();
            foreach (RoadEdge road in closedRoads)
            {
                int rowIndex = dgvClosedRoads.Rows.Add(road.From.Id, road.To.Id, road.DistanceKm.ToString("0.0"));
                dgvClosedRoads.Rows[rowIndex].Tag = road;
            }

            pnlNetworkMap.ShowClosedRoads(closedRoads);
            tabRoadClosures.Text = $"Tramos cerrados ({closedRoads.Length})";
        }

        private void FillRouteSheet(RoutePlan plan)
        {
            dgvRouteSheet.Rows.Clear();
            foreach (RouteLeg leg in plan.GetLegs())
            {
                dgvRouteSheet.Rows.Add(leg.Number, leg.From.Id, leg.To.Id, Describe(leg.To.NodeType),
                    leg.DistanceKm.ToString("0.0"), leg.CumulativeKm.ToString("0.0"),
                    leg.CumulativeMinutes.ToString("0"));
            }
        }

        private void FillTrace(RoutePlan plan)
        {
            ShortestPathTraceStep<string>[] trace = plan.GetTrace();
            dgvDijkstraTrace.Rows.Clear();
            foreach (ShortestPathTraceStep<string> step in trace)
            {
                string neighbor = step.TryGetNeighbor(out string? neighborId) ? neighborId : "—";
                dgvDijkstraTrace.Rows.Add(step.StepNumber, Describe(step.Action), step.Vertex,
                    FormatKm(step.VertexDistance), neighbor, FormatKm(step.EdgeWeight),
                    FormatKm(step.PreviousDistance), FormatKm(step.CandidateDistance), step.HeapSize);
            }

            tabDijkstraTrace.Text = $"Traza de Dijkstra ({trace.Length} pasos)";
        }

        // ================= Animación de la traza (async/await con cancelación) =================

        private async Task AnimateTraceAsync()
        {
            if (currentPlan is null)
            {
                return;
            }

            using var cancellation = new CancellationTokenSource();
            animationCancellation = cancellation;
            EnterAnimationMode();
            bool completed = await TryPlayTraceAsync(currentPlan.GetTrace(), cancellation.Token);
            animationCancellation = null;
            if (IsDisposed)
            {
                return;
            }

            LeaveAnimationMode();
            lblRouteSummary.Text = completed
                ? $"Animación terminada. {DescribePlan(currentPlan)}"
                : "Animación cancelada.";
        }

        // try/catch en su propia función: la cancelación es un final normal de la animación, no un error.
        private async Task<bool> TryPlayTraceAsync(ShortestPathTraceStep<string>[] trace, CancellationToken token)
        {
            try
            {
                await PlayTraceAsync(trace, token);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
        }

        // Task.Delay espera sin bloquear el hilo de la interfaz (prohibido Thread.Sleep y DoEvents).
        private async Task PlayTraceAsync(ShortestPathTraceStep<string>[] trace, CancellationToken token)
        {
            pnlNetworkMap.ClearTraceMarks();
            tabRouteDetails.SelectedTab = tabDijkstraTrace;
            for (int index = 0; index < trace.Length; index++)
            {
                ShowTraceStep(trace[index], trace.Length);
                await Task.Delay(AnimationDelayMilliseconds(), token);
            }
        }

        private void ShowTraceStep(ShortestPathTraceStep<string> step, int totalSteps)
        {
            dgvDijkstraTrace.CurrentCell = dgvDijkstraTrace.Rows[step.StepNumber - 1].Cells[0];
            lblRouteSummary.Text = $"Paso {step.StepNumber} de {totalSteps}: {Describe(step.Action)} en {step.Vertex}.";
            if (step.Action == ShortestPathTraceAction.Settle)
            {
                pnlNetworkMap.MarkSettled(step.Vertex);
            }
            else if (step.TryGetNeighbor(out string? neighbor))
            {
                pnlNetworkMap.MarkRelaxation(step.Vertex, neighbor);
            }
            else
            {
                pnlNetworkMap.MarkCurrent(step.Vertex);
            }
        }

        // Velocidad 1 (lenta) a 10 (rápida): de 1,000 ms a 100 ms por paso.
        private int AnimationDelayMilliseconds() => 1_100 - trkAnimationSpeed.Value * 100;

        private void EnterAnimationMode()
        {
            btnCalculateRoute.Enabled = false;
            btnAnimateTrace.Enabled = false;
            btnCloseRoad.Enabled = false;
            btnReopenRoad.Enabled = false;
            btnReopenAllRoads.Enabled = false;
            btnCancelAnimation.Enabled = true;
        }

        private void LeaveAnimationMode()
        {
            btnCalculateRoute.Enabled = true;
            btnAnimateTrace.Enabled = currentPlan is not null;
            btnCloseRoad.Enabled = selectedRoad is not null;
            btnReopenRoad.Enabled = true;
            btnReopenAllRoads.Enabled = true;
            btnCancelAnimation.Enabled = false;
            pnlNetworkMap.ClearTraceMarks();
        }
    }
}
