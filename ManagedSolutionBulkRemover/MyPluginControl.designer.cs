namespace ManagedSolutionBulkRemover
{
    partial class MyPluginControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyPluginControl));
            this.toolStripMenu = new System.Windows.Forms.ToolStrip();
            this.tsbGetSolutions = new System.Windows.Forms.ToolStripButton();
            this.tssSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRemoveUnamangedLayers = new System.Windows.Forms.ToolStripButton();
            this.tssSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tslFilter = new System.Windows.Forms.ToolStripLabel();
            this.tstbFilter = new System.Windows.Forms.ToolStripTextBox();
            this.tssSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSelectAll = new System.Windows.Forms.ToolStripButton();
            this.tsbClearSelection = new System.Windows.Forms.ToolStripButton();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSelectionCount = new System.Windows.Forms.Label();
            this.managedSolutionsDataGrid = new System.Windows.Forms.DataGridView();
            this.lblOutput = new System.Windows.Forms.Label();
            this.rtbLogs = new System.Windows.Forms.RichTextBox();
            this.closeBanner = new System.Windows.Forms.Label();
            this.bannerBox = new System.Windows.Forms.PictureBox();
            this.toolStripMenu.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.managedSolutionsDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bannerBox)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStripMenu
            // 
            this.toolStripMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStripMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbGetSolutions,
            this.tssSeparator1,
            this.tsbRemoveUnamangedLayers,
            this.tssSeparator2,
            this.tslFilter,
            this.tstbFilter,
            this.tssSeparator3,
            this.tsbSelectAll,
            this.tsbClearSelection});
            this.toolStripMenu.Location = new System.Drawing.Point(0, 0);
            this.toolStripMenu.Name = "toolStripMenu";
            this.toolStripMenu.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStripMenu.Size = new System.Drawing.Size(1440, 34);
            this.toolStripMenu.TabIndex = 4;
            this.toolStripMenu.Text = "toolStrip1";
            // 
            // tsbGetSolutions
            // 
            this.tsbGetSolutions.Image = ((System.Drawing.Image)(resources.GetObject("tsbGetSolutions.Image")));
            this.tsbGetSolutions.Name = "tsbGetSolutions";
            this.tsbGetSolutions.Size = new System.Drawing.Size(158, 29);
            this.tsbGetSolutions.Text = "Load Solutions";
            this.tsbGetSolutions.Click += new System.EventHandler(this.tsbGetSolutions_Click);
            // 
            // tssSeparator1
            // 
            this.tssSeparator1.Name = "tssSeparator1";
            this.tssSeparator1.Size = new System.Drawing.Size(6, 34);
            // 
            // tsbRemoveUnamangedLayers
            // 
            this.tsbRemoveUnamangedLayers.Image = ((System.Drawing.Image)(resources.GetObject("tsbRemoveUnamangedLayers.Image")));
            this.tsbRemoveUnamangedLayers.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRemoveUnamangedLayers.Name = "tsbRemoveUnamangedLayers";
            this.tsbRemoveUnamangedLayers.Size = new System.Drawing.Size(167, 29);
            this.tsbRemoveUnamangedLayers.Text = "Delete solutions";
            this.tsbRemoveUnamangedLayers.Click += new System.EventHandler(this.tsbDeleteSolutions_Click);
            // 
            // tssSeparator2
            // 
            this.tssSeparator2.Name = "tssSeparator2";
            this.tssSeparator2.Size = new System.Drawing.Size(6, 34);
            // 
            // tslFilter
            // 
            this.tslFilter.Name = "tslFilter";
            this.tslFilter.Size = new System.Drawing.Size(50, 29);
            this.tslFilter.Text = "Filter:";
            // 
            // tstbFilter
            // 
            this.tstbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tstbFilter.Name = "tstbFilter";
            this.tstbFilter.Size = new System.Drawing.Size(250, 34);
            this.tstbFilter.ToolTipText = "Filter by unique name or friendly name";
            this.tstbFilter.TextChanged += new System.EventHandler(this.tstbFilter_TextChanged);
            // 
            // tssSeparator3
            // 
            this.tssSeparator3.Name = "tssSeparator3";
            this.tssSeparator3.Size = new System.Drawing.Size(6, 34);
            // 
            // tsbSelectAll
            // 
            this.tsbSelectAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSelectAll.Name = "tsbSelectAll";
            this.tsbSelectAll.Size = new System.Drawing.Size(86, 29);
            this.tsbSelectAll.Text = "Select all";
            this.tsbSelectAll.ToolTipText = "Select all solutions shown in the list";
            this.tsbSelectAll.Click += new System.EventHandler(this.tsbSelectAll_Click);
            // 
            // tsbClearSelection
            // 
            this.tsbClearSelection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClearSelection.Name = "tsbClearSelection";
            this.tsbClearSelection.Size = new System.Drawing.Size(134, 29);
            this.tsbClearSelection.Text = "Clear selection";
            this.tsbClearSelection.ToolTipText = "Clear selection of all solutions";
            this.tsbClearSelection.Click += new System.EventHandler(this.tsbClearSelection_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblSelectionCount, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.managedSolutionsDataGrid, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblOutput, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.rtbLogs, 1, 2);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(10, 52);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1430, 808);
            this.tableLayoutPanel2.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Select managed solutions";
            // 
            // lblSelectionCount
            // 
            this.lblSelectionCount.AutoSize = true;
            this.lblSelectionCount.Location = new System.Drawing.Point(4, 20);
            this.lblSelectionCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectionCount.Name = "lblSelectionCount";
            this.lblSelectionCount.Size = new System.Drawing.Size(116, 20);
            this.lblSelectionCount.TabIndex = 11;
            this.lblSelectionCount.Text = "0 selected of 0";
            // 
            // managedSolutionsDataGrid
            // 
            this.managedSolutionsDataGrid.AccessibleName = "";
            this.managedSolutionsDataGrid.AllowUserToAddRows = false;
            this.managedSolutionsDataGrid.AllowUserToDeleteRows = false;
            this.managedSolutionsDataGrid.AllowUserToResizeRows = false;
            this.managedSolutionsDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.managedSolutionsDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.managedSolutionsDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.managedSolutionsDataGrid.Location = new System.Drawing.Point(4, 25);
            this.managedSolutionsDataGrid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.managedSolutionsDataGrid.Name = "managedSolutionsDataGrid";
            this.managedSolutionsDataGrid.RowHeadersVisible = false;
            this.managedSolutionsDataGrid.RowHeadersWidth = 82;
            this.managedSolutionsDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.managedSolutionsDataGrid.ShowEditingIcon = false;
            this.managedSolutionsDataGrid.Size = new System.Drawing.Size(421, 791);
            this.managedSolutionsDataGrid.TabIndex = 1;
            this.managedSolutionsDataGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.managedSolutionsDataGrid_CellValueChanged);
            this.managedSolutionsDataGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.managedSolutionsDataGrid_CurrentCellDirtyStateChanged);
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(433, 0);
            this.lblOutput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(58, 20);
            this.lblOutput.TabIndex = 10;
            this.lblOutput.Text = "Output";
            // 
            // rtbLogs
            // 
            this.rtbLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbLogs.Location = new System.Drawing.Point(433, 25);
            this.rtbLogs.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rtbLogs.Name = "rtbLogs";
            this.rtbLogs.Size = new System.Drawing.Size(993, 791);
            this.rtbLogs.TabIndex = 2;
            this.rtbLogs.Text = "";
            // 
            // closeBanner
            // 
            this.closeBanner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.closeBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.closeBanner.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeBanner.Location = new System.Drawing.Point(1408, 23);
            this.closeBanner.Name = "closeBanner";
            this.closeBanner.Size = new System.Drawing.Size(20, 20);
            this.closeBanner.TabIndex = 11;
            this.closeBanner.Text = "X";
            this.closeBanner.Visible = false;
            // 
            // bannerBox
            // 
            this.bannerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bannerBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bannerBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bannerBox.Location = new System.Drawing.Point(802, 23);
            this.bannerBox.Name = "bannerBox";
            this.bannerBox.Size = new System.Drawing.Size(600, 250);
            this.bannerBox.TabIndex = 10;
            this.bannerBox.TabStop = false;
            this.bannerBox.Visible = false;
            // 
            // MyPluginControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.closeBanner);
            this.Controls.Add(this.bannerBox);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.toolStripMenu);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "MyPluginControl";
            this.Size = new System.Drawing.Size(1440, 865);
            this.Load += new System.EventHandler(this.MyPluginControl_Load);
            this.toolStripMenu.ResumeLayout(false);
            this.toolStripMenu.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.managedSolutionsDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bannerBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip toolStripMenu;
        private System.Windows.Forms.ToolStripButton tsbGetSolutions;
        private System.Windows.Forms.ToolStripSeparator tssSeparator1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView managedSolutionsDataGrid;
        private System.Windows.Forms.ToolStripButton tsbRemoveUnamangedLayers;
        private System.Windows.Forms.RichTextBox rtbLogs;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Label closeBanner;
        private System.Windows.Forms.PictureBox bannerBox;
        private System.Windows.Forms.ToolStripSeparator tssSeparator2;
        private System.Windows.Forms.ToolStripLabel tslFilter;
        private System.Windows.Forms.ToolStripTextBox tstbFilter;
        private System.Windows.Forms.ToolStripSeparator tssSeparator3;
        private System.Windows.Forms.ToolStripButton tsbSelectAll;
        private System.Windows.Forms.ToolStripButton tsbClearSelection;
        private System.Windows.Forms.Label lblSelectionCount;
    }
}
