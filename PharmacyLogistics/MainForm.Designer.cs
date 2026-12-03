namespace PharmacyLogistics
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabOrdersDispatch = new TabPage();
            grpPending = new GroupBox();
            dgvPending = new DataGridView();
            colPendingPosition = new DataGridViewTextBoxColumn();
            colPendingOrder = new DataGridViewTextBoxColumn();
            colPendingCustomer = new DataGridViewTextBoxColumn();
            colPendingPriority = new DataGridViewTextBoxColumn();
            colPendingArrival = new DataGridViewTextBoxColumn();
            colPendingWeight = new DataGridViewTextBoxColumn();
            colPendingColdChain = new DataGridViewTextBoxColumn();
            grpDispatched = new GroupBox();
            dgvDispatched = new DataGridView();
            colDispatchedOrder = new DataGridViewTextBoxColumn();
            colDispatchedTracking = new DataGridViewTextBoxColumn();
            colDispatchedPriority = new DataGridViewTextBoxColumn();
            colDispatchedVehicle = new DataGridViewTextBoxColumn();
            colDispatchedWeight = new DataGridViewTextBoxColumn();
            grpReceived = new GroupBox();
            dgvReceived = new DataGridView();
            colReceivedOrder = new DataGridViewTextBoxColumn();
            colReceivedCustomer = new DataGridViewTextBoxColumn();
            colReceivedServiceLevel = new DataGridViewTextBoxColumn();
            colReceivedPriority = new DataGridViewTextBoxColumn();
            colReceivedArrival = new DataGridViewTextBoxColumn();
            pnlDispatchActions = new Panel();
            btnClassifyReceived = new Button();
            btnDispatchNext = new Button();
            btnUndoLast = new Button();
            lblDispatchStatus = new Label();
            grpAuditLog = new GroupBox();
            dgvAuditLog = new DataGridView();
            colAuditNumber = new DataGridViewTextBoxColumn();
            colAuditDescription = new DataGridViewTextBoxColumn();
            grpNewOrder = new GroupBox();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            lblServiceLevel = new Label();
            rdbStandard = new RadioButton();
            rdbExpress = new RadioButton();
            lblMedicine = new Label();
            cmbMedicine = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            btnAddLine = new Button();
            dgvOrderLines = new DataGridView();
            colLineCode = new DataGridViewTextBoxColumn();
            colLineMedicine = new DataGridViewTextBoxColumn();
            colLineQuantity = new DataGridViewTextBoxColumn();
            btnRemoveLine = new Button();
            btnRegisterOrder = new Button();
            tabCatalogSearch = new TabPage();
            tabRoutes = new TabPage();
            tabSortingBenchmarks = new TabPage();
            lblScenarioSummary = new Label();
            tabMain.SuspendLayout();
            tabOrdersDispatch.SuspendLayout();
            grpPending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPending).BeginInit();
            grpDispatched.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDispatched).BeginInit();
            grpReceived.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReceived).BeginInit();
            pnlDispatchActions.SuspendLayout();
            grpAuditLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).BeginInit();
            grpNewOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderLines).BeginInit();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Controls.Add(tabOrdersDispatch);
            tabMain.Controls.Add(tabCatalogSearch);
            tabMain.Controls.Add(tabRoutes);
            tabMain.Controls.Add(tabSortingBenchmarks);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1200, 722);
            tabMain.TabIndex = 0;
            //
            // tabOrdersDispatch
            //
            tabOrdersDispatch.Controls.Add(grpPending);
            tabOrdersDispatch.Controls.Add(grpDispatched);
            tabOrdersDispatch.Controls.Add(grpReceived);
            tabOrdersDispatch.Controls.Add(pnlDispatchActions);
            tabOrdersDispatch.Controls.Add(grpAuditLog);
            tabOrdersDispatch.Controls.Add(grpNewOrder);
            tabOrdersDispatch.Location = new Point(4, 24);
            tabOrdersDispatch.Name = "tabOrdersDispatch";
            tabOrdersDispatch.Padding = new Padding(3);
            tabOrdersDispatch.Size = new Size(1192, 694);
            tabOrdersDispatch.TabIndex = 0;
            tabOrdersDispatch.Text = "Pedidos y Despacho";
            tabOrdersDispatch.UseVisualStyleBackColor = true;
            //
            // grpPending
            //
            grpPending.Controls.Add(dgvPending);
            grpPending.Dock = DockStyle.Fill;
            grpPending.Location = new Point(303, 217);
            grpPending.Name = "grpPending";
            grpPending.Size = new Size(626, 274);
            grpPending.TabIndex = 3;
            grpPending.TabStop = false;
            grpPending.Text = "Cola de despacho (por prioridad)";
            //
            // dgvPending
            //
            dgvPending.AllowUserToAddRows = false;
            dgvPending.AllowUserToDeleteRows = false;
            dgvPending.AllowUserToResizeRows = false;
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPending.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPending.Columns.AddRange(new DataGridViewColumn[] { colPendingPosition, colPendingOrder, colPendingCustomer, colPendingPriority, colPendingArrival, colPendingWeight, colPendingColdChain });
            dgvPending.Dock = DockStyle.Fill;
            dgvPending.Location = new Point(3, 19);
            dgvPending.MultiSelect = false;
            dgvPending.Name = "dgvPending";
            dgvPending.ReadOnly = true;
            dgvPending.RowHeadersVisible = false;
            dgvPending.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPending.Size = new Size(620, 252);
            dgvPending.TabIndex = 0;
            //
            // colPendingPosition
            //
            colPendingPosition.FillWeight = 40F;
            colPendingPosition.HeaderText = "#";
            colPendingPosition.Name = "colPendingPosition";
            colPendingPosition.ReadOnly = true;
            //
            // colPendingOrder
            //
            colPendingOrder.FillWeight = 80F;
            colPendingOrder.HeaderText = "Pedido";
            colPendingOrder.Name = "colPendingOrder";
            colPendingOrder.ReadOnly = true;
            //
            // colPendingCustomer
            //
            colPendingCustomer.FillWeight = 150F;
            colPendingCustomer.HeaderText = "Cliente";
            colPendingCustomer.Name = "colPendingCustomer";
            colPendingCustomer.ReadOnly = true;
            //
            // colPendingPriority
            //
            colPendingPriority.FillWeight = 90F;
            colPendingPriority.HeaderText = "Prioridad";
            colPendingPriority.Name = "colPendingPriority";
            colPendingPriority.ReadOnly = true;
            //
            // colPendingArrival
            //
            colPendingArrival.FillWeight = 60F;
            colPendingArrival.HeaderText = "Llegada";
            colPendingArrival.Name = "colPendingArrival";
            colPendingArrival.ReadOnly = true;
            //
            // colPendingWeight
            //
            colPendingWeight.FillWeight = 70F;
            colPendingWeight.HeaderText = "Peso (kg)";
            colPendingWeight.Name = "colPendingWeight";
            colPendingWeight.ReadOnly = true;
            //
            // colPendingColdChain
            //
            colPendingColdChain.FillWeight = 50F;
            colPendingColdChain.HeaderText = "Frío";
            colPendingColdChain.Name = "colPendingColdChain";
            colPendingColdChain.ReadOnly = true;
            //
            // grpDispatched
            //
            grpDispatched.Controls.Add(dgvDispatched);
            grpDispatched.Dock = DockStyle.Bottom;
            grpDispatched.Location = new Point(303, 491);
            grpDispatched.Name = "grpDispatched";
            grpDispatched.Size = new Size(626, 200);
            grpDispatched.TabIndex = 4;
            grpDispatched.TabStop = false;
            grpDispatched.Text = "Despachados";
            //
            // dgvDispatched
            //
            dgvDispatched.AllowUserToAddRows = false;
            dgvDispatched.AllowUserToDeleteRows = false;
            dgvDispatched.AllowUserToResizeRows = false;
            dgvDispatched.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDispatched.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDispatched.Columns.AddRange(new DataGridViewColumn[] { colDispatchedOrder, colDispatchedTracking, colDispatchedPriority, colDispatchedVehicle, colDispatchedWeight });
            dgvDispatched.Dock = DockStyle.Fill;
            dgvDispatched.Location = new Point(3, 19);
            dgvDispatched.MultiSelect = false;
            dgvDispatched.Name = "dgvDispatched";
            dgvDispatched.ReadOnly = true;
            dgvDispatched.RowHeadersVisible = false;
            dgvDispatched.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDispatched.Size = new Size(620, 178);
            dgvDispatched.TabIndex = 0;
            //
            // colDispatchedOrder
            //
            colDispatchedOrder.HeaderText = "Pedido";
            colDispatchedOrder.Name = "colDispatchedOrder";
            colDispatchedOrder.ReadOnly = true;
            //
            // colDispatchedTracking
            //
            colDispatchedTracking.HeaderText = "Guía";
            colDispatchedTracking.Name = "colDispatchedTracking";
            colDispatchedTracking.ReadOnly = true;
            //
            // colDispatchedPriority
            //
            colDispatchedPriority.HeaderText = "Prioridad";
            colDispatchedPriority.Name = "colDispatchedPriority";
            colDispatchedPriority.ReadOnly = true;
            //
            // colDispatchedVehicle
            //
            colDispatchedVehicle.HeaderText = "Vehículo";
            colDispatchedVehicle.Name = "colDispatchedVehicle";
            colDispatchedVehicle.ReadOnly = true;
            //
            // colDispatchedWeight
            //
            colDispatchedWeight.HeaderText = "Peso (kg)";
            colDispatchedWeight.Name = "colDispatchedWeight";
            colDispatchedWeight.ReadOnly = true;
            //
            // grpReceived
            //
            grpReceived.Controls.Add(dgvReceived);
            grpReceived.Dock = DockStyle.Top;
            grpReceived.Location = new Point(303, 67);
            grpReceived.Name = "grpReceived";
            grpReceived.Size = new Size(626, 150);
            grpReceived.TabIndex = 2;
            grpReceived.TabStop = false;
            grpReceived.Text = "Recibidos (FIFO)";
            //
            // dgvReceived
            //
            dgvReceived.AllowUserToAddRows = false;
            dgvReceived.AllowUserToDeleteRows = false;
            dgvReceived.AllowUserToResizeRows = false;
            dgvReceived.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceived.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceived.Columns.AddRange(new DataGridViewColumn[] { colReceivedOrder, colReceivedCustomer, colReceivedServiceLevel, colReceivedPriority, colReceivedArrival });
            dgvReceived.Dock = DockStyle.Fill;
            dgvReceived.Location = new Point(3, 19);
            dgvReceived.MultiSelect = false;
            dgvReceived.Name = "dgvReceived";
            dgvReceived.ReadOnly = true;
            dgvReceived.RowHeadersVisible = false;
            dgvReceived.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceived.Size = new Size(620, 128);
            dgvReceived.TabIndex = 0;
            //
            // colReceivedOrder
            //
            colReceivedOrder.HeaderText = "Pedido";
            colReceivedOrder.Name = "colReceivedOrder";
            colReceivedOrder.ReadOnly = true;
            //
            // colReceivedCustomer
            //
            colReceivedCustomer.FillWeight = 150F;
            colReceivedCustomer.HeaderText = "Cliente";
            colReceivedCustomer.Name = "colReceivedCustomer";
            colReceivedCustomer.ReadOnly = true;
            //
            // colReceivedServiceLevel
            //
            colReceivedServiceLevel.HeaderText = "Servicio";
            colReceivedServiceLevel.Name = "colReceivedServiceLevel";
            colReceivedServiceLevel.ReadOnly = true;
            //
            // colReceivedPriority
            //
            colReceivedPriority.HeaderText = "Prioridad";
            colReceivedPriority.Name = "colReceivedPriority";
            colReceivedPriority.ReadOnly = true;
            //
            // colReceivedArrival
            //
            colReceivedArrival.FillWeight = 60F;
            colReceivedArrival.HeaderText = "Llegada";
            colReceivedArrival.Name = "colReceivedArrival";
            colReceivedArrival.ReadOnly = true;
            //
            // pnlDispatchActions
            //
            pnlDispatchActions.Controls.Add(btnClassifyReceived);
            pnlDispatchActions.Controls.Add(btnDispatchNext);
            pnlDispatchActions.Controls.Add(btnUndoLast);
            pnlDispatchActions.Controls.Add(lblDispatchStatus);
            pnlDispatchActions.Dock = DockStyle.Top;
            pnlDispatchActions.Location = new Point(303, 3);
            pnlDispatchActions.Name = "pnlDispatchActions";
            pnlDispatchActions.Size = new Size(626, 64);
            pnlDispatchActions.TabIndex = 1;
            //
            // btnClassifyReceived
            //
            btnClassifyReceived.Location = new Point(6, 6);
            btnClassifyReceived.Name = "btnClassifyReceived";
            btnClassifyReceived.Size = new Size(120, 30);
            btnClassifyReceived.TabIndex = 0;
            btnClassifyReceived.Text = "Clasificar recibidos";
            btnClassifyReceived.UseVisualStyleBackColor = true;
            btnClassifyReceived.Click += btnClassifyReceived_Click;
            //
            // btnDispatchNext
            //
            btnDispatchNext.Location = new Point(132, 6);
            btnDispatchNext.Name = "btnDispatchNext";
            btnDispatchNext.Size = new Size(120, 30);
            btnDispatchNext.TabIndex = 1;
            btnDispatchNext.Text = "Despachar siguiente";
            btnDispatchNext.UseVisualStyleBackColor = true;
            btnDispatchNext.Click += btnDispatchNext_Click;
            //
            // btnUndoLast
            //
            btnUndoLast.Location = new Point(258, 6);
            btnUndoLast.Name = "btnUndoLast";
            btnUndoLast.Size = new Size(170, 30);
            btnUndoLast.TabIndex = 2;
            btnUndoLast.Text = "Revertir última operación";
            btnUndoLast.UseVisualStyleBackColor = true;
            btnUndoLast.Click += btnUndoLast_Click;
            //
            // lblDispatchStatus
            //
            lblDispatchStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDispatchStatus.AutoEllipsis = true;
            lblDispatchStatus.Location = new Point(6, 40);
            lblDispatchStatus.Name = "lblDispatchStatus";
            lblDispatchStatus.Size = new Size(614, 20);
            lblDispatchStatus.TabIndex = 3;
            lblDispatchStatus.Text = "Listo.";
            lblDispatchStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // grpAuditLog
            //
            grpAuditLog.Controls.Add(dgvAuditLog);
            grpAuditLog.Dock = DockStyle.Right;
            grpAuditLog.Location = new Point(929, 3);
            grpAuditLog.Name = "grpAuditLog";
            grpAuditLog.Size = new Size(260, 688);
            grpAuditLog.TabIndex = 5;
            grpAuditLog.TabStop = false;
            grpAuditLog.Text = "Bitácora de auditoría";
            //
            // dgvAuditLog
            //
            dgvAuditLog.AllowUserToAddRows = false;
            dgvAuditLog.AllowUserToDeleteRows = false;
            dgvAuditLog.AllowUserToResizeRows = false;
            dgvAuditLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuditLog.Columns.AddRange(new DataGridViewColumn[] { colAuditNumber, colAuditDescription });
            dgvAuditLog.Dock = DockStyle.Fill;
            dgvAuditLog.Location = new Point(3, 19);
            dgvAuditLog.MultiSelect = false;
            dgvAuditLog.Name = "dgvAuditLog";
            dgvAuditLog.ReadOnly = true;
            dgvAuditLog.RowHeadersVisible = false;
            dgvAuditLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditLog.Size = new Size(254, 666);
            dgvAuditLog.TabIndex = 0;
            //
            // colAuditNumber
            //
            colAuditNumber.FillWeight = 25F;
            colAuditNumber.HeaderText = "#";
            colAuditNumber.Name = "colAuditNumber";
            colAuditNumber.ReadOnly = true;
            //
            // colAuditDescription
            //
            colAuditDescription.HeaderText = "Operación (la más reciente arriba)";
            colAuditDescription.Name = "colAuditDescription";
            colAuditDescription.ReadOnly = true;
            //
            // grpNewOrder
            //
            grpNewOrder.Controls.Add(lblCustomer);
            grpNewOrder.Controls.Add(cmbCustomer);
            grpNewOrder.Controls.Add(lblServiceLevel);
            grpNewOrder.Controls.Add(rdbStandard);
            grpNewOrder.Controls.Add(rdbExpress);
            grpNewOrder.Controls.Add(lblMedicine);
            grpNewOrder.Controls.Add(cmbMedicine);
            grpNewOrder.Controls.Add(lblQuantity);
            grpNewOrder.Controls.Add(nudQuantity);
            grpNewOrder.Controls.Add(btnAddLine);
            grpNewOrder.Controls.Add(dgvOrderLines);
            grpNewOrder.Controls.Add(btnRemoveLine);
            grpNewOrder.Controls.Add(btnRegisterOrder);
            grpNewOrder.Dock = DockStyle.Left;
            grpNewOrder.Location = new Point(3, 3);
            grpNewOrder.Name = "grpNewOrder";
            grpNewOrder.Size = new Size(300, 688);
            grpNewOrder.TabIndex = 0;
            grpNewOrder.TabStop = false;
            grpNewOrder.Text = "Registrar pedido";
            //
            // lblCustomer
            //
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(12, 24);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(47, 15);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Cliente:";
            //
            // cmbCustomer
            //
            cmbCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(12, 44);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(276, 23);
            cmbCustomer.TabIndex = 1;
            cmbCustomer.Format += cmbCustomer_Format;
            //
            // lblServiceLevel
            //
            lblServiceLevel.AutoSize = true;
            lblServiceLevel.Location = new Point(12, 76);
            lblServiceLevel.Name = "lblServiceLevel";
            lblServiceLevel.Size = new Size(101, 15);
            lblServiceLevel.TabIndex = 2;
            lblServiceLevel.Text = "Nivel de servicio:";
            //
            // rdbStandard
            //
            rdbStandard.AutoSize = true;
            rdbStandard.Checked = true;
            rdbStandard.Location = new Point(12, 96);
            rdbStandard.Name = "rdbStandard";
            rdbStandard.Size = new Size(71, 19);
            rdbStandard.TabIndex = 3;
            rdbStandard.TabStop = true;
            rdbStandard.Text = "Estándar";
            rdbStandard.UseVisualStyleBackColor = true;
            //
            // rdbExpress
            //
            rdbExpress.AutoSize = true;
            rdbExpress.Location = new Point(100, 96);
            rdbExpress.Name = "rdbExpress";
            rdbExpress.Size = new Size(64, 19);
            rdbExpress.TabIndex = 4;
            rdbExpress.Text = "Express";
            rdbExpress.UseVisualStyleBackColor = true;
            //
            // lblMedicine
            //
            lblMedicine.AutoSize = true;
            lblMedicine.Location = new Point(12, 126);
            lblMedicine.Name = "lblMedicine";
            lblMedicine.Size = new Size(79, 15);
            lblMedicine.TabIndex = 5;
            lblMedicine.Text = "Medicamento:";
            //
            // cmbMedicine
            //
            cmbMedicine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.DropDownWidth = 460;
            cmbMedicine.FormattingEnabled = true;
            cmbMedicine.Location = new Point(12, 146);
            cmbMedicine.Name = "cmbMedicine";
            cmbMedicine.Size = new Size(276, 23);
            cmbMedicine.TabIndex = 6;
            cmbMedicine.Format += cmbMedicine_Format;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(12, 178);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(58, 15);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Cantidad:";
            //
            // nudQuantity
            //
            nudQuantity.Location = new Point(12, 198);
            nudQuantity.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(70, 23);
            nudQuantity.TabIndex = 8;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddLine
            //
            btnAddLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddLine.Location = new Point(90, 196);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(198, 27);
            btnAddLine.TabIndex = 9;
            btnAddLine.Text = "Agregar renglón";
            btnAddLine.UseVisualStyleBackColor = true;
            btnAddLine.Click += btnAddLine_Click;
            //
            // dgvOrderLines
            //
            dgvOrderLines.AllowUserToAddRows = false;
            dgvOrderLines.AllowUserToDeleteRows = false;
            dgvOrderLines.AllowUserToResizeRows = false;
            dgvOrderLines.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderLines.Columns.AddRange(new DataGridViewColumn[] { colLineCode, colLineMedicine, colLineQuantity });
            dgvOrderLines.Location = new Point(12, 232);
            dgvOrderLines.MultiSelect = false;
            dgvOrderLines.Name = "dgvOrderLines";
            dgvOrderLines.ReadOnly = true;
            dgvOrderLines.RowHeadersVisible = false;
            dgvOrderLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderLines.Size = new Size(276, 400);
            dgvOrderLines.TabIndex = 10;
            //
            // colLineCode
            //
            colLineCode.FillWeight = 70F;
            colLineCode.HeaderText = "Clave";
            colLineCode.Name = "colLineCode";
            colLineCode.ReadOnly = true;
            //
            // colLineMedicine
            //
            colLineMedicine.FillWeight = 160F;
            colLineMedicine.HeaderText = "Medicamento";
            colLineMedicine.Name = "colLineMedicine";
            colLineMedicine.ReadOnly = true;
            //
            // colLineQuantity
            //
            colLineQuantity.FillWeight = 45F;
            colLineQuantity.HeaderText = "Cant.";
            colLineQuantity.Name = "colLineQuantity";
            colLineQuantity.ReadOnly = true;
            //
            // btnRemoveLine
            //
            btnRemoveLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemoveLine.Location = new Point(12, 642);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(130, 32);
            btnRemoveLine.TabIndex = 11;
            btnRemoveLine.Text = "Quitar renglón";
            btnRemoveLine.UseVisualStyleBackColor = true;
            btnRemoveLine.Click += btnRemoveLine_Click;
            //
            // btnRegisterOrder
            //
            btnRegisterOrder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRegisterOrder.Location = new Point(158, 642);
            btnRegisterOrder.Name = "btnRegisterOrder";
            btnRegisterOrder.Size = new Size(130, 32);
            btnRegisterOrder.TabIndex = 12;
            btnRegisterOrder.Text = "Registrar pedido";
            btnRegisterOrder.UseVisualStyleBackColor = true;
            btnRegisterOrder.Click += btnRegisterOrder_Click;
            //
            // tabCatalogSearch
            //
            tabCatalogSearch.Location = new Point(4, 24);
            tabCatalogSearch.Name = "tabCatalogSearch";
            tabCatalogSearch.Padding = new Padding(3);
            tabCatalogSearch.Size = new Size(1192, 694);
            tabCatalogSearch.TabIndex = 1;
            tabCatalogSearch.Text = "Catálogo y Búsqueda";
            tabCatalogSearch.UseVisualStyleBackColor = true;
            //
            // tabRoutes
            //
            tabRoutes.Location = new Point(4, 24);
            tabRoutes.Name = "tabRoutes";
            tabRoutes.Padding = new Padding(3);
            tabRoutes.Size = new Size(1192, 694);
            tabRoutes.TabIndex = 2;
            tabRoutes.Text = "Rutas";
            tabRoutes.UseVisualStyleBackColor = true;
            //
            // tabSortingBenchmarks
            //
            tabSortingBenchmarks.Location = new Point(4, 24);
            tabSortingBenchmarks.Name = "tabSortingBenchmarks";
            tabSortingBenchmarks.Padding = new Padding(3);
            tabSortingBenchmarks.Size = new Size(1192, 694);
            tabSortingBenchmarks.TabIndex = 3;
            tabSortingBenchmarks.Text = "Ordenamiento y Benchmarks";
            tabSortingBenchmarks.UseVisualStyleBackColor = true;
            //
            // lblScenarioSummary
            //
            lblScenarioSummary.Dock = DockStyle.Bottom;
            lblScenarioSummary.Location = new Point(0, 722);
            lblScenarioSummary.Name = "lblScenarioSummary";
            lblScenarioSummary.Padding = new Padding(6, 0, 6, 0);
            lblScenarioSummary.Size = new Size(1200, 28);
            lblScenarioSummary.TabIndex = 1;
            lblScenarioSummary.Text = "Datos de ejemplo: sin cargar";
            lblScenarioSummary.TextAlign = ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(tabMain);
            Controls.Add(lblScenarioSummary);
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PharmacyLogistics — Logística de farmacias";
            tabMain.ResumeLayout(false);
            tabOrdersDispatch.ResumeLayout(false);
            grpPending.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPending).EndInit();
            grpDispatched.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDispatched).EndInit();
            grpReceived.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReceived).EndInit();
            pnlDispatchActions.ResumeLayout(false);
            grpAuditLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAuditLog).EndInit();
            grpNewOrder.ResumeLayout(false);
            grpNewOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderLines).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabOrdersDispatch;
        private TabPage tabCatalogSearch;
        private TabPage tabRoutes;
        private TabPage tabSortingBenchmarks;
        private Label lblScenarioSummary;
        private GroupBox grpNewOrder;
        private Label lblCustomer;
        private ComboBox cmbCustomer;
        private Label lblServiceLevel;
        private RadioButton rdbStandard;
        private RadioButton rdbExpress;
        private Label lblMedicine;
        private ComboBox cmbMedicine;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnAddLine;
        private DataGridView dgvOrderLines;
        private DataGridViewTextBoxColumn colLineCode;
        private DataGridViewTextBoxColumn colLineMedicine;
        private DataGridViewTextBoxColumn colLineQuantity;
        private Button btnRemoveLine;
        private Button btnRegisterOrder;
        private GroupBox grpAuditLog;
        private DataGridView dgvAuditLog;
        private DataGridViewTextBoxColumn colAuditNumber;
        private DataGridViewTextBoxColumn colAuditDescription;
        private Panel pnlDispatchActions;
        private Button btnClassifyReceived;
        private Button btnDispatchNext;
        private Button btnUndoLast;
        private Label lblDispatchStatus;
        private GroupBox grpReceived;
        private DataGridView dgvReceived;
        private DataGridViewTextBoxColumn colReceivedOrder;
        private DataGridViewTextBoxColumn colReceivedCustomer;
        private DataGridViewTextBoxColumn colReceivedServiceLevel;
        private DataGridViewTextBoxColumn colReceivedPriority;
        private DataGridViewTextBoxColumn colReceivedArrival;
        private GroupBox grpDispatched;
        private DataGridView dgvDispatched;
        private DataGridViewTextBoxColumn colDispatchedOrder;
        private DataGridViewTextBoxColumn colDispatchedTracking;
        private DataGridViewTextBoxColumn colDispatchedPriority;
        private DataGridViewTextBoxColumn colDispatchedVehicle;
        private DataGridViewTextBoxColumn colDispatchedWeight;
        private GroupBox grpPending;
        private DataGridView dgvPending;
        private DataGridViewTextBoxColumn colPendingPosition;
        private DataGridViewTextBoxColumn colPendingOrder;
        private DataGridViewTextBoxColumn colPendingCustomer;
        private DataGridViewTextBoxColumn colPendingPriority;
        private DataGridViewTextBoxColumn colPendingArrival;
        private DataGridViewTextBoxColumn colPendingWeight;
        private DataGridViewTextBoxColumn colPendingColdChain;
    }
}
