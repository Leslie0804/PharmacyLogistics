using PharmacyLogistics.Domain;
using PharmacyLogistics.Services;
using static PharmacyLogistics.UI.DisplayText;

namespace PharmacyLogistics
{
    // Pestaña "Pedidos y Despacho" (Fase 3): captura de pedidos, buffer de recepción, cola de prioridad y pila.
    public partial class MainForm
    {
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

        private void btnAddCustomer_Click(object? sender, EventArgs e) => RunDispatchAction(AddCustomer);

        private void cmbNewCustomerAddress_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DistributionNode node)
            {
                e.Value = $"{Describe(node)} (C.P. {node.PostalCode})";
            }
        }

        private void PrepareCustomerControls()
        {
            cmbCustomer.Items.AddRange(customerRegistry.GetCustomers());
            cmbCustomer.SelectedIndex = 0;
            cmbNewCustomerAddress.Items.AddRange(customerRegistry.GetDeliveryAddresses());
            cmbNewCustomerAddress.SelectedIndex = 0;
        }

        // El cliente nuevo se agrega al final de la lista y queda seleccionado para capturar su pedido.
        private string AddCustomer()
        {
            var address = (DistributionNode)cmbNewCustomerAddress.SelectedItem!;
            Customer customer = customerRegistry.Register(txtNewCustomerName.Text, address);
            cmbCustomer.SelectedIndex = cmbCustomer.Items.Add(customer);
            txtNewCustomerName.Clear();
            return $"Cliente {customer.Id} — {customer.Name} agregado en {address.Name}.";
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
    }
}
