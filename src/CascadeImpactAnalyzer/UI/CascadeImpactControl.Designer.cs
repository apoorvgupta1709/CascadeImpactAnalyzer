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
        private ToolStripButton tsbLinkedIn;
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
        private CheckBox chkTreeImpactedOnly;
        private Button btnTreeExpand;
        private Button btnTreeCollapse;

        private TabControl tcResults;
        private TabPage tpBreakdown;
        private Panel pnlBreakdownFilter;
        private Label lblGridFilter;
        private ComboBox cbGridFilter;
        private Label lblGridSearch;
        private TextBox txtGridSearch;
        private Label lblGridCounter;
        private DataGridView dgvBreakdown;

        private TabPage tpAffectedRecords;
        private Panel pnlAffectedToolbar;
        private Label lblAffectedFilter;
        private ComboBox cbAffectedTableFilter;
        private Label lblAffectedSearch;
        private TextBox txtAffectedSearch;
        private Button btnCopySelectedRecordId;
        private Button btnCopyAllAffectedIds;
        private Button btnOpenRecordInBrowser;
        private Label lblAffectedCounter;
        private DataGridView dgvAffectedRecords;
        private Panel pnlNoAffectedRecords;
        private Label lblNoAffectedRecordsMessage;

        private TabPage tpBlockers;
        private Panel pnlBlockersToolbar;
        private Label lblBlockersSummary;
        private Button btnCopyBlockerIds;
        private DataGridView dgvBlockers;
        private Panel pnlNoBlockers;
        private Label lblNoBlockersMessage;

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
            this.tsbLinkedIn = new ToolStripButton();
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
            this.chkTreeImpactedOnly = new CheckBox();
            this.btnTreeExpand = new Button();
            this.btnTreeCollapse = new Button();

            // Tabs
            this.tcResults = new TabControl();

            // Tab 1: Breakdown
            this.tpBreakdown = new TabPage();
            this.pnlBreakdownFilter = new Panel();
            this.lblGridFilter = new Label();
            this.cbGridFilter = new ComboBox();
            this.lblGridSearch = new Label();
            this.txtGridSearch = new TextBox();
            this.lblGridCounter = new Label();
            this.dgvBreakdown = new DataGridView();

            // Tab 2: Affected Records
            this.tpAffectedRecords = new TabPage();
            this.pnlAffectedToolbar = new Panel();
            this.lblAffectedFilter = new Label();
            this.cbAffectedTableFilter = new ComboBox();
            this.lblAffectedSearch = new Label();
            this.txtAffectedSearch = new TextBox();
            this.btnCopySelectedRecordId = new Button();
            this.btnCopyAllAffectedIds = new Button();
            this.btnOpenRecordInBrowser = new Button();
            this.lblAffectedCounter = new Label();
            this.dgvAffectedRecords = new DataGridView();
            this.pnlNoAffectedRecords = new Panel();
            this.lblNoAffectedRecordsMessage = new Label();

            // Tab 2: Blockers
            this.tpBlockers = new TabPage();
            this.pnlBlockersToolbar = new Panel();
            this.lblBlockersSummary = new Label();
            this.btnCopyBlockerIds = new Button();
            this.dgvBlockers = new DataGridView();
            this.pnlNoBlockers = new Panel();
            this.lblNoBlockersMessage = new Label();

            // Tab 3: POA
            this.tpPoa = new TabPage();
            this.pnlPoaContent = new Panel();
            this.lblPoaTitle = new Label();
            this.lblPoaDetails = new Label();

            // Tab 4: Recommendations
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
            this.toolStripMain.Height = 38;
            this.toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStripMain.BackColor = Color.FromArgb(248, 250, 252);
            this.toolStripMain.Items.AddRange(new ToolStripItem[] {
                this.tsbCalculate,
                this.toolStripSeparator1,
                this.tsddbExport,
                this.toolStripSeparator2,
                this.tsbLinkedIn,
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

            this.tsbLinkedIn.Alignment = ToolStripItemAlignment.Right;
            this.tsbLinkedIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.tsbLinkedIn.ForeColor = Color.FromArgb(10, 102, 194);
            this.tsbLinkedIn.Text = "🔗 LinkedIn";
            this.tsbLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.tsbLinkedIn.Click += new EventHandler(this.tsbLinkedIn_Click);

            this.tsbSponsor.Alignment = ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.tsbSponsor.ForeColor = Color.FromArgb(219, 39, 119);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.Click += new EventHandler(this.tsbSponsor_Click);

            this.tsbClose.Alignment = ToolStripItemAlignment.Right;
            this.tsbClose.Text = "Close";
            this.tsbClose.Click += new EventHandler(this.tsbClose_Click);

            // -------------------------------------------------------------
            // pnlSelectionHeader (Organized Grouped Controls)
            // -------------------------------------------------------------
            this.pnlSelectionHeader.Dock = DockStyle.Top;
            this.pnlSelectionHeader.Height = 84;
            this.pnlSelectionHeader.Padding = new Padding(12, 8, 12, 8);
            this.pnlSelectionHeader.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlSelectionHeader.BorderStyle = BorderStyle.FixedSingle;

            // Row 1: Target Table, Mode, Action
            this.lblTable.Text = "Target Table:";
            this.lblTable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTable.Location = new Point(12, 12);
            this.lblTable.AutoSize = true;

            this.cbTables.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbTables.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbTables.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbTables.Location = new Point(102, 8);
            this.cbTables.Size = new Size(260, 26);
            this.cbTables.SelectedIndexChanged += new EventHandler(this.cbTables_SelectedIndexChanged);

            this.btnRefreshTables.Text = "↻";
            this.btnRefreshTables.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnRefreshTables.Location = new Point(366, 7);
            this.btnRefreshTables.Size = new Size(30, 28);
            this.btnRefreshTables.Click += new EventHandler(this.btnRefreshTables_Click);

            this.lblMode.Text = "Simulation Scope:";
            this.lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblMode.Location = new Point(410, 12);
            this.lblMode.AutoSize = true;

            this.cbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbMode.Items.AddRange(new object[] {
                "Record Mode (Exact Blast Count & Blocker Search)",
                "Table Schema Mode (Deep Relationship Hierarchy)"
            });
            this.cbMode.SelectedIndex = 0;
            this.cbMode.Location = new Point(540, 8);
            this.cbMode.Size = new Size(320, 26);
            this.cbMode.SelectedIndexChanged += new EventHandler(this.cbMode_SelectedIndexChanged);

            this.lblAction.Text = "Action Type:";
            this.lblAction.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAction.Location = new Point(880, 12);
            this.lblAction.AutoSize = true;

            this.cbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbAction.Items.AddRange(new object[] {
                "Delete (Simulate Deletion & RestrictBlockers)",
                "Assign (Simulate Owner Cascading)",
                "Share (Simulate POA Table Explosion)",
                "Unshare (Simulate Access Revocation)",
                "Reparent (Simulate Hierarchy Cascade)",
                "Merge (Simulate Subordinate Cascade)"
            });
            this.cbAction.SelectedIndex = 0;
            this.cbAction.Location = new Point(965, 8);
            this.cbAction.Size = new Size(270, 26);

            // Row 2: Select Record, Max Depth
            this.lblRecord.Text = "Select Record:";
            this.lblRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRecord.Location = new Point(12, 48);
            this.lblRecord.AutoSize = true;

            this.cbRecords.DropDownStyle = ComboBoxStyle.DropDown;
            this.cbRecords.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.cbRecords.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbRecords.Location = new Point(102, 45);
            this.cbRecords.Size = new Size(395, 26);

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
            this.cbDepth.Size = new Size(260, 26);

            this.pnlSelectionHeader.Controls.AddRange(new Control[] {
                this.lblTable, this.cbTables, this.btnRefreshTables,
                this.lblMode, this.cbMode,
                this.lblAction, this.cbAction,
                this.lblRecord, this.cbRecords,
                this.lblDepth, this.cbDepth
            });

            // -------------------------------------------------------------
            // pnlKpiContainer (Modern KPI Cards)
            // -------------------------------------------------------------
            this.pnlKpiContainer.Dock = DockStyle.Top;
            this.pnlKpiContainer.Height = 72;
            this.pnlKpiContainer.Padding = new Padding(12, 6, 12, 6);
            this.pnlKpiContainer.BackColor = Color.White;

            int kpiWidth = 195;
            int kpiHeight = 58;
            int gap = 10;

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
            // splitContainerMain (360px left, rest right)
            // -------------------------------------------------------------
            this.splitContainerMain.Dock = DockStyle.Fill;
            this.splitContainerMain.SplitterDistance = 370;

            // Tree View Header with "Impacted Only" Filter
            this.pnlTreeHeader.Dock = DockStyle.Top;
            this.pnlTreeHeader.Height = 36;
            this.pnlTreeHeader.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlTreeHeader.Padding = new Padding(8, 6, 8, 6);

            this.lblTreeHeader.Text = "🌳 Cascade Tree";
            this.lblTreeHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblTreeHeader.Location = new Point(8, 9);
            this.lblTreeHeader.AutoSize = true;

            this.chkTreeImpactedOnly.Text = "Impacted Only (>0)";
            this.chkTreeImpactedOnly.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.chkTreeImpactedOnly.ForeColor = Color.FromArgb(37, 99, 235);
            this.chkTreeImpactedOnly.Checked = true;
            this.chkTreeImpactedOnly.Location = new Point(135, 8);
            this.chkTreeImpactedOnly.AutoSize = true;
            this.chkTreeImpactedOnly.CheckedChanged += new EventHandler(this.chkTreeImpactedOnly_CheckedChanged);

            this.btnTreeExpand.Text = "+";
            this.btnTreeExpand.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnTreeExpand.Location = new Point(285, 5);
            this.btnTreeExpand.Size = new Size(30, 26);
            this.btnTreeExpand.Click += new EventHandler(this.btnTreeExpand_Click);

            this.btnTreeCollapse.Text = "-";
            this.btnTreeCollapse.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnTreeCollapse.Location = new Point(320, 5);
            this.btnTreeCollapse.Size = new Size(30, 26);
            this.btnTreeCollapse.Click += new EventHandler(this.btnTreeCollapse_Click);

            this.pnlTreeHeader.Controls.AddRange(new Control[] {
                this.lblTreeHeader, this.chkTreeImpactedOnly, this.btnTreeExpand, this.btnTreeCollapse
            });

            this.tvCascadeHierarchy.Dock = DockStyle.Fill;
            this.tvCascadeHierarchy.Font = new Font("Segoe UI", 9F);
            this.tvCascadeHierarchy.ShowNodeToolTips = true;
            this.tvCascadeHierarchy.AfterSelect += new TreeViewEventHandler(this.tvCascadeHierarchy_AfterSelect);

            this.splitContainerMain.Panel1.Controls.Add(this.tvCascadeHierarchy);
            this.splitContainerMain.Panel1.Controls.Add(this.pnlTreeHeader);

            // -------------------------------------------------------------
            // TabControl & TabPages
            // -------------------------------------------------------------
            this.tcResults.Dock = DockStyle.Fill;
            this.tcResults.Font = new Font("Segoe UI", 9F);

            // Tab 1: Breakdown
            this.tpBreakdown.Text = "📊 Relationship Breakdown & Heatmap";
            this.pnlBreakdownFilter.Dock = DockStyle.Top;
            this.pnlBreakdownFilter.Height = 40;
            this.pnlBreakdownFilter.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlBreakdownFilter.Padding = new Padding(10, 6, 10, 6);

            this.lblGridFilter.Text = "Filter:";
            this.lblGridFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblGridFilter.Location = new Point(10, 10);
            this.lblGridFilter.AutoSize = true;

            this.cbGridFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbGridFilter.Items.AddRange(new object[] {
                "Show Impacted Relationships Only (>0 Records or Blockers)",
                "Show All Relationships (Entire Schema)",
                "Show Restrict Rules Only",
                "Show Cascade All / Active Rules Only"
            });
            this.cbGridFilter.SelectedIndex = 0;
            this.cbGridFilter.Location = new Point(55, 6);
            this.cbGridFilter.Size = new Size(360, 26);
            this.cbGridFilter.SelectedIndexChanged += new EventHandler(this.cbGridFilter_SelectedIndexChanged);

            this.lblGridSearch.Text = "Search:";
            this.lblGridSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblGridSearch.Location = new Point(435, 10);
            this.lblGridSearch.AutoSize = true;

            this.txtGridSearch.Location = new Point(490, 6);
            this.txtGridSearch.Size = new Size(180, 26);
            this.txtGridSearch.TextChanged += new EventHandler(this.txtGridSearch_TextChanged);

            this.lblGridCounter.Text = "Showing 0 relationships";
            this.lblGridCounter.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblGridCounter.Location = new Point(685, 10);
            this.lblGridCounter.AutoSize = true;

            this.pnlBreakdownFilter.Controls.AddRange(new Control[] {
                this.lblGridFilter, this.cbGridFilter, this.lblGridSearch, this.txtGridSearch, this.lblGridCounter
            });

            this.dgvBreakdown.Dock = DockStyle.Fill;
            this.dgvBreakdown.AllowUserToAddRows = false;
            this.dgvBreakdown.AllowUserToDeleteRows = false;
            this.dgvBreakdown.ReadOnly = true;
            this.dgvBreakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBreakdown.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBreakdown.RowHeadersVisible = false;

            this.tpBreakdown.Controls.Add(this.dgvBreakdown);
            this.tpBreakdown.Controls.Add(this.pnlBreakdownFilter);

            // -------------------------------------------------------------
            // Tab 2: Affected Records
            // -------------------------------------------------------------
            this.tpAffectedRecords.Text = "🎯 Affected Records (0)";
            this.pnlAffectedToolbar.Dock = DockStyle.Top;
            this.pnlAffectedToolbar.Height = 40;
            this.pnlAffectedToolbar.BackColor = Color.FromArgb(248, 250, 252);
            this.pnlAffectedToolbar.Padding = new Padding(10, 6, 10, 6);

            this.lblAffectedFilter.Text = "Table:";
            this.lblAffectedFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAffectedFilter.Location = new Point(10, 10);
            this.lblAffectedFilter.AutoSize = true;

            this.cbAffectedTableFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbAffectedTableFilter.Location = new Point(55, 6);
            this.cbAffectedTableFilter.Size = new Size(180, 26);
            this.cbAffectedTableFilter.SelectedIndexChanged += new EventHandler(this.cbAffectedTableFilter_SelectedIndexChanged);

            this.lblAffectedSearch.Text = "Search:";
            this.lblAffectedSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAffectedSearch.Location = new Point(245, 10);
            this.lblAffectedSearch.AutoSize = true;

            this.txtAffectedSearch.Location = new Point(300, 6);
            this.txtAffectedSearch.Size = new Size(150, 26);
            this.txtAffectedSearch.TextChanged += new EventHandler(this.txtAffectedSearch_TextChanged);

            this.btnCopySelectedRecordId.Text = "📋 Copy Selected ID";
            this.btnCopySelectedRecordId.Location = new Point(460, 5);
            this.btnCopySelectedRecordId.Size = new Size(140, 28);
            this.btnCopySelectedRecordId.Click += new EventHandler(this.btnCopySelectedRecordId_Click);

            this.btnCopyAllAffectedIds.Text = "📋 Copy All IDs";
            this.btnCopyAllAffectedIds.Location = new Point(605, 5);
            this.btnCopyAllAffectedIds.Size = new Size(115, 28);
            this.btnCopyAllAffectedIds.Click += new EventHandler(this.btnCopyAllAffectedIds_Click);

            this.btnOpenRecordInBrowser.Text = "🌐 Open in Dynamics 365";
            this.btnOpenRecordInBrowser.Location = new Point(725, 5);
            this.btnOpenRecordInBrowser.Size = new Size(165, 28);
            this.btnOpenRecordInBrowser.Click += new EventHandler(this.btnOpenRecordInBrowser_Click);

            this.lblAffectedCounter.Text = "Showing 0 records";
            this.lblAffectedCounter.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblAffectedCounter.Location = new Point(900, 10);
            this.lblAffectedCounter.AutoSize = true;

            this.pnlAffectedToolbar.Controls.AddRange(new Control[] {
                this.lblAffectedFilter, this.cbAffectedTableFilter,
                this.lblAffectedSearch, this.txtAffectedSearch,
                this.btnCopySelectedRecordId, this.btnCopyAllAffectedIds,
                this.btnOpenRecordInBrowser, this.lblAffectedCounter
            });

            this.dgvAffectedRecords.Dock = DockStyle.Fill;
            this.dgvAffectedRecords.AllowUserToAddRows = false;
            this.dgvAffectedRecords.AllowUserToDeleteRows = false;
            this.dgvAffectedRecords.ReadOnly = true;
            this.dgvAffectedRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAffectedRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAffectedRecords.RowHeadersVisible = false;
            this.dgvAffectedRecords.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvAffectedRecords_CellDoubleClick);

            this.pnlNoAffectedRecords.Dock = DockStyle.Fill;
            this.pnlNoAffectedRecords.BackColor = Color.FromArgb(240, 253, 244);
            this.lblNoAffectedRecordsMessage.Text = "✅ No child records are affected by this action.\r\n\r\nRun a simulation with a record that has child relationships.";
            this.lblNoAffectedRecordsMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblNoAffectedRecordsMessage.ForeColor = Color.FromArgb(22, 101, 52);
            this.lblNoAffectedRecordsMessage.Location = new Point(40, 50);
            this.lblNoAffectedRecordsMessage.AutoSize = true;
            this.pnlNoAffectedRecords.Controls.Add(this.lblNoAffectedRecordsMessage);

            this.tpAffectedRecords.Controls.Add(this.dgvAffectedRecords);
            this.tpAffectedRecords.Controls.Add(this.pnlNoAffectedRecords);
            this.tpAffectedRecords.Controls.Add(this.pnlAffectedToolbar);

            // Tab 3: Restrict Blockers
            this.tpBlockers.Text = "🛑 Restrict Delete Blockers (0)";

            this.pnlBlockersToolbar.Dock = DockStyle.Top;
            this.pnlBlockersToolbar.Height = 38;
            this.pnlBlockersToolbar.BackColor = Color.FromArgb(254, 242, 242);
            this.pnlBlockersToolbar.Padding = new Padding(10, 6, 10, 6);

            this.lblBlockersSummary.Text = "Records preventing deletion of parent:";
            this.lblBlockersSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBlockersSummary.ForeColor = Color.FromArgb(185, 28, 28);
            this.lblBlockersSummary.Location = new Point(10, 9);
            this.lblBlockersSummary.AutoSize = true;

            this.btnCopyBlockerIds.Text = "📋 Copy Record IDs";
            this.btnCopyBlockerIds.Location = new Point(320, 5);
            this.btnCopyBlockerIds.Size = new Size(150, 28);
            this.btnCopyBlockerIds.Click += new EventHandler(this.btnCopyBlockerIds_Click);

            this.pnlBlockersToolbar.Controls.AddRange(new Control[] { this.lblBlockersSummary, this.btnCopyBlockerIds });

            this.dgvBlockers.Dock = DockStyle.Fill;
            this.dgvBlockers.AllowUserToAddRows = false;
            this.dgvBlockers.AllowUserToDeleteRows = false;
            this.dgvBlockers.ReadOnly = true;
            this.dgvBlockers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBlockers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBlockers.RowHeadersVisible = false;
            this.dgvBlockers.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvBlockers_CellDoubleClick);

            this.pnlNoBlockers.Dock = DockStyle.Fill;
            this.pnlNoBlockers.BackColor = Color.FromArgb(240, 253, 244);
            this.lblNoBlockersMessage.Text = "✅ No RestrictDelete Blockers Found!\r\n\r\nThis record is not constrained by RestrictDelete child relationships.";
            this.lblNoBlockersMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblNoBlockersMessage.ForeColor = Color.FromArgb(22, 101, 52);
            this.lblNoBlockersMessage.Location = new Point(40, 50);
            this.lblNoBlockersMessage.AutoSize = true;
            this.pnlNoBlockers.Controls.Add(this.lblNoBlockersMessage);

            this.tpBlockers.Controls.Add(this.dgvBlockers);
            this.tpBlockers.Controls.Add(this.pnlNoBlockers);
            this.tpBlockers.Controls.Add(this.pnlBlockersToolbar);

            // Tab 3: POA Impact
            this.tpPoa.Text = "💣 POA Table Explosion Analysis";
            this.pnlPoaContent.Dock = DockStyle.Fill;
            this.pnlPoaContent.Padding = new Padding(24);
            this.pnlPoaContent.BackColor = Color.White;

            this.lblPoaTitle.Text = "PrincipalObjectAccess (POA) Table Expansion Impact";
            this.lblPoaTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblPoaTitle.Location = new Point(24, 20);
            this.lblPoaTitle.AutoSize = true;

            this.lblPoaDetails.Text = "Select 'Share' or 'Unshare' action and run calculation to simulate POA table explosion.";
            this.lblPoaDetails.Font = new Font("Segoe UI", 10F);
            this.lblPoaDetails.Location = new Point(24, 60);
            this.lblPoaDetails.Size = new Size(820, 350);

            this.pnlPoaContent.Controls.AddRange(new Control[] { this.lblPoaTitle, this.lblPoaDetails });
            this.tpPoa.Controls.Add(this.pnlPoaContent);

            // Tab 4: Recommendations
            this.tpRecommendations.Text = "💡 Safety Advisor & Optimization";
            this.txtRecommendations.Dock = DockStyle.Fill;
            this.txtRecommendations.Multiline = true;
            this.txtRecommendations.ReadOnly = true;
            this.txtRecommendations.ScrollBars = ScrollBars.Vertical;
            this.txtRecommendations.Font = new Font("Segoe UI", 10F);
            this.txtRecommendations.BackColor = Color.FromArgb(248, 250, 252);
            this.tpRecommendations.Controls.Add(this.txtRecommendations);

            this.tcResults.TabPages.AddRange(new TabPage[] {
                this.tpBreakdown, this.tpAffectedRecords, this.tpBlockers, this.tpPoa, this.tpRecommendations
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
