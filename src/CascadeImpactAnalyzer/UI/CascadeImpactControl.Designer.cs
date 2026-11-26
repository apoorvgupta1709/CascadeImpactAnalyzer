using System;
using System.Drawing;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;

namespace CascadeImpactAnalyzer.UI
{
    partial class CascadeImpactControl
    {
        private System.ComponentModel.IContainer components = null;

        private ToolStrip toolStripMain;
        private ToolStripButton tsbCalculate;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripDropDownButton tsddbExport;
        private ToolStripMenuItem tsmiExportHtml;
        private ToolStripMenuItem tsmiExportCsv;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbSponsor;
        private ToolStripButton tsbClose;

        private Panel pnlSelectionHeader;
        private Label lblTable;
        private ComboBox cbTables;
        private Label lblMode;
        private ComboBox cbMode;
        private Label lblAction;
        private ComboBox cbAction;
        private Label lblRecord;
        private ComboBox cbRecords;
        private Label lblDepth;
        private ComboBox cbDepth;
        private Button btnRefreshTables;

        private Panel pnlKpiContainer;
        private Panel pnlKpiTotalRadius;
        private Label lblKpiTotalRadiusTitle;
        private Label lblKpiTotalRadiusValue;
        private Panel pnlKpiDirectChildren;
        private Label lblKpiDirectChildrenTitle;
        private Label lblKpiDirectChildrenValue;
        private Panel pnlKpiDeepDescendants;
        private Label lblKpiDeepDescendantsTitle;
        private Label lblKpiDeepDescendantsValue;
        private Panel pnlKpiRestrictBlockers;
        private Label lblKpiRestrictBlockersTitle;
        private Label lblKpiRestrictBlockersValue;
        private Panel pnlKpiTimeoutRisk;
        private Label lblKpiTimeoutRiskTitle;
        private Label lblKpiTimeoutRiskValue;
        private Panel pnlKpiPoaImpact;
        private Label lblKpiPoaImpactTitle;
        private Label lblKpiPoaImpactValue;

        private SplitContainer splitContainerMain;
        private TreeView tvCascadeHierarchy;
        private Panel pnlTreeHeader;
        private Label lblTreeHeader;

        private TabControl tcResults;
        private TabPage tpBreakdown;
        private DataGridView dgvBreakdown;
        private TabPage tpBlockers;
        private DataGridView dgvBlockers;
        private TabPage tpPoa;
        private Panel pnlPoaContent;
        private Label lblPoaTitle;
        private Label lblPoaDetails;
        private TabPage tpRecommendations;
        private TextBox txtRecommendations;

        private StatusStrip statusStripBottom;
        private ToolStripStatusLabel tslStatus;
        private ToolStripProgressBar tspbProgress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ToolStrip
            this.toolStripMain = new ToolStrip();
            this.tsbCalculate = new ToolStripButton();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.tsddbExport = new ToolStripDropDownButton();
            this.tsmiExportHtml = new ToolStripMenuItem();
            this.tsmiExportCsv = new ToolStripMenuItem();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.tsbSponsor = new ToolStripButton();
            this.tsbClose = new ToolStripButton();

            // Header Selection Controls
            this.pnlSelectionHeader = new Panel();
            this.lblTable = new Label();
            this.cbTables = new ComboBox();
            this.btnRefreshTables = new Button();
            this.lblMode = new Label();
            this.cbMode = new ComboBox();
            this.lblAction = new Label();
            this.cbAction = new ComboBox();
            this.lblRecord = new Label();
            this.cbRecords = new ComboBox();
            this.lblDepth = new Label();
            this.cbDepth = new ComboBox();

            // KPI Panels
            this.pnlKpiContainer = new Panel();
            this.pnlKpiTotalRadius = new Panel();
            this.lblKpiTotalRadiusTitle = new Label();
            this.lblKpiTotalRadiusValue = new Label();
            this.pnlKpiDirectChildren = new Panel();
            this.lblKpiDirectChildrenTitle = new Label();
            this.lblKpiDirectChildrenValue = new Label();
            this.pnlKpiDeepDescendants = new Panel();
            this.lblKpiDeepDescendantsTitle = new Label();
            this.lblKpiDeepDescendantsValue = new Label();
            this.pnlKpiRestrictBlockers = new Panel();
            this.lblKpiRestrictBlockersTitle = new Label();
            this.lblKpiRestrictBlockersValue = new Label();
            this.pnlKpiTimeoutRisk = new Panel();
            this.lblKpiTimeoutRiskTitle = new Label();
            this.lblKpiTimeoutRiskValue = new Label();
            this.pnlKpiPoaImpact = new Panel();
            this.lblKpiPoaImpactTitle = new Label();
            this.lblKpiPoaImpactValue = new Label();

            // Main Split
            this.splitContainerMain = new SplitContainer();
            this.tvCascadeHierarchy = new TreeView();
            this.pnlTreeHeader = new Panel();
            this.lblTreeHeader = new Label();

            // Tabs
            this.tcResults = new TabControl();
            this.tpBreakdown = new TabPage();
            this.dgvBreakdown = new DataGridView();
            this.tpBlockers = new TabPage();
            this.dgvBlockers = new DataGridView();
            this.tpPoa = new TabPage();
            this.pnlPoaContent = new Panel();
            this.lblPoaTitle = new Label();
            this.lblPoaDetails = new Label();
            this.tpRecommendations = new TabPage();
            this.txtRecommendations = new TextBox();

            // Status Bar
            this.statusStripBottom = new StatusStrip();
            this.tslStatus = new ToolStripStatusLabel();
            this.tspbProgress = new ToolStripProgressBar();

            this.SuspendLayout();

            // -------------------------------------------------------------
            // toolStripMain
            // -------------------------------------------------------------
            this.toolStripMain.AutoSize = false;
            this.toolStripMain.Height = 36;
            this.toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStripMain.Items.AddRange(new ToolStripItem[] {
                this.tsbCalculate,
                this.toolStripSeparator1,
                this.tsddbExport,
                this.toolStripSeparator2,
                this.tsbSponsor,
                this.tsbClose
            });

            this.tsbCalculate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.tsbCalculate.ForeColor = Color.FromArgb(16, 185, 129);
            this.tsbCalculate.Text = "⚡ Calculate Blast Radius";
            this.tsbCalculate.Click += new EventHandler(this.tsbCalculate_Click);

            this.tsddbExport.Font = new Font("Segoe UI", 9F);
            this.tsddbExport.Text = "📥 Export Audit Report";
            this.tsddbExport.DropDownItems.AddRange(new ToolStripItem[] {
                this.tsmiExportHtml,
                this.tsmiExportCsv
            });

            this.tsmiExportHtml.Text = "🌐 Export Pre-Flight HTML Report";
            this.tsmiExportHtml.Click += new EventHandler(this.tsmiExportHtml_Click);

            this.tsmiExportCsv.Text = "📊 Export Breakdown to CSV";
            this.tsmiExportCsv.Click += new EventHandler(this.tsmiExportCsv_Click);

            this.tsbSponsor.Alignment = ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.tsbSponsor.ForeColor = Color.FromArgb(219, 39, 119);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.Click += new EventHandler(this.tsbSponsor_Click);

            this.tsbClose.Alignment = ToolStripItemAlignment.Right;
            this.tsbClose.Text = "Close";
            this.tsbClose.Click += new EventHandler(this.tsbClose_Click);

            // -------------------------------------------------------------
            // pnlSelectionHeader (Zero Blank Fields Standard)
            // -------------------------------------------------------------
            this.pnlSelectionHeader.Dock = DockStyle.Top;
            this.pnlSelectionHeader.Height = 84;
            this.pnlSelectionHeader.Padding = new Padding(12, 8, 12, 8);
            this.pnlSelectionHeader.BackColor = Color.FromArgb(248, 250, 252);

            // Row 1: Table, Mode, Action
            this.lblTable.Text = "Target Table:";
            this.lblTable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTable.Location = new Point(12, 12);
            this.lblTable.AutoSize = true;

            this.cbTables.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbTables.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbTables.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbTables.Location = new Point(105, 8);
            this.cbTables.Size = new Size(260, 26);
            this.cbTables.SelectedIndexChanged += new EventHandler(this.cbTables_SelectedIndexChanged);

            this.btnRefreshTables.Text = "↻";
            this.btnRefreshTables.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnRefreshTables.Location = new Point(370, 7);
            this.btnRefreshTables.Size = new Size(30, 28);
            this.btnRefreshTables.Click += new EventHandler(this.btnRefreshTables_Click);

            this.lblMode.Text = "Simulation Scope:";
            this.lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblMode.Location = new Point(415, 12);
            this.lblMode.AutoSize = true;

            this.cbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbMode.Items.AddRange(new object[] {
                "Record Mode (Exact Blast Count & Blocker Search)",
                "Table Schema Mode (Deep Relationship Hierarchy)"
            });
            this.cbMode.SelectedIndex = 0;
            this.cbMode.Location = new Point(545, 8);
            this.cbMode.Size = new Size(310, 26);
            this.cbMode.SelectedIndexChanged += new EventHandler(this.cbMode_SelectedIndexChanged);

            this.lblAction.Text = "Action Type:";
            this.lblAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAction.Location = new Point(870, 12);
            this.lblAction.AutoSize = true;

            this.cbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbAction.Items.AddRange(new object[] {
                "Delete (Simulate Deletion & RestrictBlockers)",
                "Assign (Simulate Owner Cascading)",
                "Share (Simulate POA Table Explosion)",
                "Unshare (Simulate Access Revocation)",
                "Reparent (Simulate Account Hierarchy Cascade)",
                "Merge (Simulate Subordinate Cascade)"
            });
            this.cbAction.SelectedIndex = 0;
            this.cbAction.Location = new Point(960, 8);
            this.cbAction.Size = new Size(270, 26);

            // Row 2: Record Selector, Max Depth
            this.lblRecord.Text = "Select Record:";
            this.lblRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecord.Location = new Point(12, 48);
            this.lblRecord.AutoSize = true;

            this.cbRecords.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbRecords.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbRecords.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbRecords.Location = new Point(105, 45);
            this.cbRecords.Size = new Size(410, 26);

            this.lblDepth.Text = "Max Cascade Depth:";
            this.lblDepth.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDepth.Location = new Point(540, 48);
            this.lblDepth.AutoSize = true;

            this.cbDepth.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbDepth.Items.AddRange(new object[] {
                "1 Level (Direct Children Only)",
                "2 Levels (Children + Grandchildren)",
                "3 Levels (Recommended Deep Scan)",
                "4 Levels (Enterprise Hierarchy)",
                "5 Levels (Full Deep Blast)"
            });
            this.cbDepth.SelectedIndex = 2;
            this.cbDepth.Location = new Point(685, 45);
            this.cbDepth.Size = new Size(250, 26);

            this.pnlSelectionHeader.Controls.AddRange(new Control[] {
                this.lblTable, this.cbTables, this.btnRefreshTables,
                this.lblMode, this.cbMode,
                this.lblAction, this.cbAction,
                this.lblRecord, this.cbRecords,
                this.lblDepth, this.cbDepth
            });

            // -------------------------------------------------------------
            // pnlKpiContainer (KPI Cards)
            // -------------------------------------------------------------
            this.pnlKpiContainer.Dock = DockStyle.Top;
            this.pnlKpiContainer.Height = 70;
            this.pnlKpiContainer.Padding = new Padding(12, 6, 12, 6);
            this.pnlKpiContainer.BackColor = Color.White;

            int kpiWidth = 195;
            int kpiHeight = 56;
            int gap = 12;

            // KPI 1: Total Radius
            this.pnlKpiTotalRadius.Location = new Point(12, 6);
            this.pnlKpiTotalRadius.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiTotalRadius.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiTotalRadius.BackColor = Color.FromArgb(248, 250, 252);
            this.lblKpiTotalRadiusTitle.Text = "TOTAL BLAST RADIUS";
            this.lblKpiTotalRadiusTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiTotalRadiusTitle.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblKpiTotalRadiusTitle.Location = new Point(8, 6);
            this.lblKpiTotalRadiusTitle.AutoSize = true;
            this.lblKpiTotalRadiusValue.Text = "0";
            this.lblKpiTotalRadiusValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiTotalRadiusValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblKpiTotalRadiusValue.Location = new Point(6, 20);
            this.lblKpiTotalRadiusValue.AutoSize = true;
            this.pnlKpiTotalRadius.Controls.AddRange(new Control[] { this.lblKpiTotalRadiusTitle, this.lblKpiTotalRadiusValue });

            // KPI 2: Direct Children
            this.pnlKpiDirectChildren.Location = new Point(12 + (kpiWidth + gap), 6);
            this.pnlKpiDirectChildren.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiDirectChildren.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiDirectChildren.BackColor = Color.FromArgb(248, 250, 252);
            this.lblKpiDirectChildrenTitle.Text = "DIRECT CHILDREN";
            this.lblKpiDirectChildrenTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiDirectChildrenTitle.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblKpiDirectChildrenTitle.Location = new Point(8, 6);
            this.lblKpiDirectChildrenTitle.AutoSize = true;
            this.lblKpiDirectChildrenValue.Text = "0";
            this.lblKpiDirectChildrenValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiDirectChildrenValue.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblKpiDirectChildrenValue.Location = new Point(6, 20);
            this.lblKpiDirectChildrenValue.AutoSize = true;
            this.pnlKpiDirectChildren.Controls.AddRange(new Control[] { this.lblKpiDirectChildrenTitle, this.lblKpiDirectChildrenValue });

            // KPI 3: Deep Descendants
            this.pnlKpiDeepDescendants.Location = new Point(12 + (kpiWidth + gap) * 2, 6);
            this.pnlKpiDeepDescendants.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiDeepDescendants.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiDeepDescendants.BackColor = Color.FromArgb(248, 250, 252);
            this.lblKpiDeepDescendantsTitle.Text = "DEEP DESCENDANTS";
            this.lblKpiDeepDescendantsTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiDeepDescendantsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblKpiDeepDescendantsTitle.Location = new Point(8, 6);
            this.lblKpiDeepDescendantsTitle.AutoSize = true;
            this.lblKpiDeepDescendantsValue.Text = "0";
            this.lblKpiDeepDescendantsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiDeepDescendantsValue.ForeColor = Color.FromArgb(147, 51, 234);
            this.lblKpiDeepDescendantsValue.Location = new Point(6, 20);
            this.lblKpiDeepDescendantsValue.AutoSize = true;
            this.pnlKpiDeepDescendants.Controls.AddRange(new Control[] { this.lblKpiDeepDescendantsTitle, this.lblKpiDeepDescendantsValue });

            // KPI 4: Restrict Blockers (Red Warning)
            this.pnlKpiRestrictBlockers.Location = new Point(12 + (kpiWidth + gap) * 3, 6);
            this.pnlKpiRestrictBlockers.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiRestrictBlockers.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiRestrictBlockers.BackColor = Color.FromArgb(254, 242, 242);
            this.lblKpiRestrictBlockersTitle.Text = "🛑 RESTRICT BLOCKERS";
            this.lblKpiRestrictBlockersTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiRestrictBlockersTitle.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblKpiRestrictBlockersTitle.Location = new Point(8, 6);
            this.lblKpiRestrictBlockersTitle.AutoSize = true;
            this.lblKpiRestrictBlockersValue.Text = "0";
            this.lblKpiRestrictBlockersValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiRestrictBlockersValue.ForeColor = Color.FromArgb(220, 38, 38);
            this.lblKpiRestrictBlockersValue.Location = new Point(6, 20);
            this.lblKpiRestrictBlockersValue.AutoSize = true;
            this.pnlKpiRestrictBlockers.Controls.AddRange(new Control[] { this.lblKpiRestrictBlockersTitle, this.lblKpiRestrictBlockersValue });

            // KPI 5: SQL Timeout Risk
            this.pnlKpiTimeoutRisk.Location = new Point(12 + (kpiWidth + gap) * 4, 6);
            this.pnlKpiTimeoutRisk.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiTimeoutRisk.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiTimeoutRisk.BackColor = Color.FromArgb(240, 253, 244);
            this.lblKpiTimeoutRiskTitle.Text = "⏱️ SQL TIMEOUT RISK";
            this.lblKpiTimeoutRiskTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiTimeoutRiskTitle.ForeColor = Color.FromArgb(22, 101, 52);
            this.lblKpiTimeoutRiskTitle.Location = new Point(8, 6);
            this.lblKpiTimeoutRiskTitle.AutoSize = true;
            this.lblKpiTimeoutRiskValue.Text = "SAFE";
            this.lblKpiTimeoutRiskValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblKpiTimeoutRiskValue.ForeColor = Color.FromArgb(22, 101, 52);
            this.lblKpiTimeoutRiskValue.Location = new Point(6, 22);
            this.lblKpiTimeoutRiskValue.AutoSize = true;
            this.pnlKpiTimeoutRisk.Controls.AddRange(new Control[] { this.lblKpiTimeoutRiskTitle, this.lblKpiTimeoutRiskValue });

            // KPI 6: POA Inflation
            this.pnlKpiPoaImpact.Location = new Point(12 + (kpiWidth + gap) * 5, 6);
            this.pnlKpiPoaImpact.Size = new Size(kpiWidth, kpiHeight);
            this.pnlKpiPoaImpact.BorderStyle = BorderStyle.FixedSingle;
            this.pnlKpiPoaImpact.BackColor = Color.FromArgb(248, 250, 252);
            this.lblKpiPoaImpactTitle.Text = "💣 POA INFLATION";
            this.lblKpiPoaImpactTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.lblKpiPoaImpactTitle.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblKpiPoaImpactTitle.Location = new Point(8, 6);
            this.lblKpiPoaImpactTitle.AutoSize = true;
            this.lblKpiPoaImpactValue.Text = "N/A";
            this.lblKpiPoaImpactValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblKpiPoaImpactValue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblKpiPoaImpactValue.Location = new Point(6, 20);
            this.lblKpiPoaImpactValue.AutoSize = true;
            this.pnlKpiPoaImpact.Controls.AddRange(new Control[] { this.lblKpiPoaImpactTitle, this.lblKpiPoaImpactValue });

            this.pnlKpiContainer.Controls.AddRange(new Control[] {
                this.pnlKpiTotalRadius, this.pnlKpiDirectChildren, this.pnlKpiDeepDescendants,
                this.pnlKpiRestrictBlockers, this.pnlKpiTimeoutRisk, this.pnlKpiPoaImpact
            });

            // -------------------------------------------------------------
            // splitContainerMain
            // -------------------------------------------------------------
            this.splitContainerMain.Dock = DockStyle.Fill;
            this.splitContainerMain.SplitterDistance = 380;
            this.splitContainerMain.FixedPanel = FixedPanel.None;

            // Tree View on Left
            this.pnlTreeHeader.Dock = DockStyle.Top;
            this.pnlTreeHeader.Height = 32;
            this.pnlTreeHeader.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlTreeHeader.Padding = new Padding(8, 6, 8, 6);
            this.lblTreeHeader.Text = "🌳 Interactive Cascade Hierarchy Tree";
            this.lblTreeHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTreeHeader.AutoSize = true;
            this.pnlTreeHeader.Controls.Add(this.lblTreeHeader);

            this.tvCascadeHierarchy.Dock = DockStyle.Fill;
            this.tvCascadeHierarchy.Font = new Font("Segoe UI", 9F);
            this.tvCascadeHierarchy.ShowNodeToolTips = true;
            this.tvCascadeHierarchy.AfterSelect += new TreeViewEventHandler(this.tvCascadeHierarchy_AfterSelect);

            this.splitContainerMain.Panel1.Controls.Add(this.tvCascadeHierarchy);
            this.splitContainerMain.Panel1.Controls.Add(this.pnlTreeHeader);

            // TabControl on Right
            this.tcResults.Dock = DockStyle.Fill;
            this.tcResults.Font = new Font("Segoe UI", 9F);

            // Tab 1: Breakdown
            this.tpBreakdown.Text = "📊 Relationship Breakdown & Heatmap";
            this.dgvBreakdown.Dock = DockStyle.Fill;
            this.dgvBreakdown.AllowUserToAddRows = false;
            this.dgvBreakdown.AllowUserToDeleteRows = false;
            this.dgvBreakdown.ReadOnly = true;
            this.dgvBreakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBreakdown.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.tpBreakdown.Controls.Add(this.dgvBreakdown);

            // Tab 2: Restrict Blockers
            this.tpBlockers.Text = "🛑 Restrict Delete Blockers (0)";
            this.dgvBlockers.Dock = DockStyle.Fill;
            this.dgvBlockers.AllowUserToAddRows = false;
            this.dgvBlockers.AllowUserToDeleteRows = false;
            this.dgvBlockers.ReadOnly = true;
            this.dgvBlockers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBlockers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBlockers.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvBlockers_CellDoubleClick);
            this.tpBlockers.Controls.Add(this.dgvBlockers);

            // Tab 3: POA Impact
            this.tpPoa.Text = "💣 POA Table Explosion Analysis";
            this.pnlPoaContent.Dock = DockStyle.Fill;
            this.pnlPoaContent.Padding = new Padding(20);
            this.pnlPoaContent.BackColor = Color.White;

            this.lblPoaTitle.Text = "PrincipalObjectAccess (POA) Table Expansion Impact";
            this.lblPoaTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPoaTitle.Location = new Point(20, 20);
            this.lblPoaTitle.AutoSize = true;

            this.lblPoaDetails.Text = "Select 'Share' or 'Unshare' action and run calculation to simulate POA table explosion.";
            this.lblPoaDetails.Font = new Font("Segoe UI", 9.5F);
            this.lblPoaDetails.Location = new Point(20, 60);
            this.lblPoaDetails.Size = new Size(800, 300);

            this.pnlPoaContent.Controls.AddRange(new Control[] { this.lblPoaTitle, this.lblPoaDetails });
            this.tpPoa.Controls.Add(this.pnlPoaContent);

            // Tab 4: Recommendations
            this.tpRecommendations.Text = "💡 Safety Advisor & Optimization";
            this.txtRecommendations.Dock = DockStyle.Fill;
            this.txtRecommendations.Multiline = true;
            this.txtRecommendations.ReadOnly = true;
            this.txtRecommendations.ScrollBars = ScrollBars.Vertical;
            this.txtRecommendations.Font = new Font("Segoe UI", 9.5F);
            this.txtRecommendations.BackColor = Color.FromArgb(248, 250, 252);
            this.tpRecommendations.Controls.Add(this.txtRecommendations);

            this.tcResults.TabPages.AddRange(new TabPage[] {
                this.tpBreakdown, this.tpBlockers, this.tpPoa, this.tpRecommendations
            });

            this.splitContainerMain.Panel2.Controls.Add(this.tcResults);

            // -------------------------------------------------------------
            // statusStripBottom
            // -------------------------------------------------------------
            this.statusStripBottom.Items.AddRange(new ToolStripItem[] {
                this.tslStatus,
                this.tspbProgress
            });
            this.tslStatus.Spring = true;
            this.tslStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.tslStatus.Text = "Ready. Connect to a Dataverse environment to calculate cascade impact.";
            this.tspbProgress.Visible = false;
            this.tspbProgress.Size = new Size(180, 16);

            // -------------------------------------------------------------
            // Root Control Assembly
            // -------------------------------------------------------------
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.pnlKpiContainer);
            this.Controls.Add(this.pnlSelectionHeader);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.statusStripBottom);

            this.Font = new Font("Segoe UI", 9F);
            this.Size = new Size(1250, 750);
            this.Load += new EventHandler(this.CascadeImpactControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
