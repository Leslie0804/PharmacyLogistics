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
            tabCatalogSearch = new TabPage();
            tabRoutes = new TabPage();
            tabSortingBenchmarks = new TabPage();
            lblScenarioSummary = new Label();
            tabMain.SuspendLayout();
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
            tabOrdersDispatch.Location = new Point(4, 24);
            tabOrdersDispatch.Name = "tabOrdersDispatch";
            tabOrdersDispatch.Padding = new Padding(3);
            tabOrdersDispatch.Size = new Size(1192, 694);
            tabOrdersDispatch.TabIndex = 0;
            tabOrdersDispatch.Text = "Pedidos y Despacho";
            tabOrdersDispatch.UseVisualStyleBackColor = true;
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
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabOrdersDispatch;
        private TabPage tabCatalogSearch;
        private TabPage tabRoutes;
        private TabPage tabSortingBenchmarks;
        private Label lblScenarioSummary;
    }
}
