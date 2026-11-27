using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CascadeImpactAnalyzer.Models;
using CascadeImpactAnalyzer.Services;
using McTools.Xrm.Connection;
using Microsoft.Xrm.Sdk;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;
using Label = System.Windows.Forms.Label;

namespace CascadeImpactAnalyzer.UI
{
    public partial class CascadeImpactControl : PluginControlBase, IGitHubPlugin, IHelpPlugin
    {
        private CascadeAnalysisService? _analysisService;
        private List<EntityMetadataItem> _tables = new List<EntityMetadataItem>();
        private List<RecordLookupItem> _records = new List<RecordLookupItem>();
        private CascadeSimulationResult? _lastResult;

        public string RepositoryName => "CascadeImpactAnalyzer";
        public string UserName => "apoorvgupta1709";
        public string HelpUrl => "https://github.com/apoorvgupta1709/CascadeImpactAnalyzer#readme";

        public CascadeImpactControl()
        {
            InitializeComponent();
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName, object parameter)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                _analysisService = new CascadeAnalysisService(newService);
                tslStatus.Text = $"Connected to {detail?.ConnectionName ?? "Dataverse"}. Loading tables...";
                LoadTables();
            }
        }

        private void CascadeImpactControl_Load(object sender, EventArgs e)
        {
            SetupDataGrids();
            if (Service != null)
            {
                _analysisService = new CascadeAnalysisService(Service);
                tslStatus.Text = "Connected to Dataverse. Loading tables...";
                LoadTables();
            }
            else
            {
                tslStatus.Text = "Ready. Connect to a Dataverse environment to begin.";
            }
        }

        private void SetupDataGrids()
        {
            // Setup Breakdown Grid
            dgvBreakdown.Columns.Clear();
            dgvBreakdown.AutoGenerateColumns = false;

            var colLvl = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lvl",
                DataPropertyName = "Level",
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            };

            var colTable = new DataGridViewTextBoxColumn
            {
                HeaderText = "Child Table",
                DataPropertyName = "ChildDisplayName",
                FillWeight = 95
            };

            var colSchema = new DataGridViewTextBoxColumn
            {
                HeaderText = "Relationship Schema",
                DataPropertyName = "RelationshipSchema",
                FillWeight = 110
            };

            var colLookup = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lookup Column",
                DataPropertyName = "LookupAttribute",
                FillWeight = 75
            };

            var colRule = new DataGridViewTextBoxColumn
            {
                HeaderText = "Cascade Rule",
                DataPropertyName = "CascadeBehavior",
                FillWeight = 70
            };

            var colCount = new DataGridViewTextBoxColumn
            {
                HeaderText = "Affected Records",
                DataPropertyName = "AffectedCount",
                FillWeight = 65,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                }
            };

            var colRisk = new DataGridViewTextBoxColumn
            {
                HeaderText = "Impact Assessment",
                DataPropertyName = "RiskBadge",
                FillWeight = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            };

            dgvBreakdown.Columns.AddRange(new DataGridViewColumn[] {
                colLvl, colTable, colSchema, colLookup, colRule, colCount, colRisk
            });

            dgvBreakdown.EnableHeadersVisualStyles = false;
            dgvBreakdown.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvBreakdown.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvBreakdown.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBreakdown.ColumnHeadersHeight = 32;
            dgvBreakdown.RowTemplate.Height = 28;
            dgvBreakdown.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvBreakdown.GridColor = Color.FromArgb(226, 232, 240);
            dgvBreakdown.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvBreakdown_CellDoubleClick);

            // Setup Affected Records Grid
            dgvAffectedRecords.Columns.Clear();
            dgvAffectedRecords.AutoGenerateColumns = false;

            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lvl", DataPropertyName = "Level", FillWeight = 25, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Child Table", DataPropertyName = "EntityDisplayName", FillWeight = 85 });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Record Name / Display", DataPropertyName = "RecordName", FillWeight = 120, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Record ID (GUID)", DataPropertyName = "RecordId", FillWeight = 110, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Consolas", 8.5F) } });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lookup Column", DataPropertyName = "LookupAttributeName", FillWeight = 70 });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Relationship Schema", DataPropertyName = "RelationshipSchemaName", FillWeight = 95 });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cascade Rule", DataPropertyName = "CascadeBehavior", FillWeight = 65 });
            dgvAffectedRecords.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Action Impact", DataPropertyName = "ActionImpact", FillWeight = 75 });

            dgvAffectedRecords.EnableHeadersVisualStyles = false;
            dgvAffectedRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
            dgvAffectedRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
            dgvAffectedRecords.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvAffectedRecords.ColumnHeadersHeight = 32;
            dgvAffectedRecords.RowTemplate.Height = 28;
            dgvAffectedRecords.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvAffectedRecords.GridColor = Color.FromArgb(226, 232, 240);

            // Setup Blockers Grid
            dgvBlockers.Columns.Clear();
            dgvBlockers.AutoGenerateColumns = false;

            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Blocking Child Table", DataPropertyName = "ChildEntityDisplayName", FillWeight = 80 });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Blocking Record Name", DataPropertyName = "ChildRecordName", FillWeight = 110, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Record ID (GUID)", DataPropertyName = "ChildRecordId", FillWeight = 90, DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Consolas", 8.5F) } });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lookup Column", DataPropertyName = "LookupAttributeName", FillWeight = 70 });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Relationship", DataPropertyName = "RelationshipSchemaName", FillWeight = 90 });

            dgvBlockers.EnableHeadersVisualStyles = false;
            dgvBlockers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            dgvBlockers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
            dgvBlockers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBlockers.ColumnHeadersHeight = 32;
            dgvBlockers.RowTemplate.Height = 28;
        }

        private void LoadTables()
        {
            if (Service == null)
            {
                ExecuteMethod(LoadTables);
                return;
            }

            if (_analysisService == null)
            {
                _analysisService = new CascadeAnalysisService(Service);
            }

            tslStatus.Text = "Retrieving all Dataverse tables...";
            tspbProgress.Visible = true;
            tspbProgress.Style = ProgressBarStyle.Marquee;
            btnRefreshTables.Enabled = false;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading Dataverse tables & metadata...",
                Work = (worker, args) =>
                {
                    args.Result = _analysisService.RetrieveAllEntities();
                },
                PostWorkCallBack = (args) =>
                {
                    btnRefreshTables.Enabled = true;
                    tspbProgress.Visible = false;
                    tspbProgress.Style = ProgressBarStyle.Blocks;

                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to load tables: {args.Error.Message}", "Error Loading Metadata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tslStatus.Text = "Error loading tables.";
                        return;
                    }

                    _tables = (List<EntityMetadataItem>)args.Result;
                    cbTables.Items.Clear();
                    cbTables.Items.AddRange(_tables.ToArray());

                    if (cbTables.Items.Count > 0)
                    {
                        var accountItem = _tables.FirstOrDefault(t => t.LogicalName.Equals("account", StringComparison.OrdinalIgnoreCase));
                        if (accountItem != null)
                        {
                            cbTables.SelectedItem = accountItem;
                        }
                        else
                        {
                            cbTables.SelectedIndex = 0;
                        }
                    }

                    tslStatus.Text = $"Loaded {_tables.Count} Dataverse tables successfully.";
                }
            });
        }

        private void cbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedTable = cbTables.SelectedItem as EntityMetadataItem;
            if (selectedTable == null) return;

            if (Service == null) return;
            if (_analysisService == null)
            {
                _analysisService = new CascadeAnalysisService(Service);
            }

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Loading recent records for {selectedTable.DisplayName}...",
                Work = (worker, args) =>
                {
                    args.Result = _analysisService.RetrieveRecentRecords(
                        selectedTable.LogicalName,
                        selectedTable.PrimaryNameAttribute,
                        selectedTable.PrimaryIdAttribute,
                        50);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null) return;

                    _records = (List<RecordLookupItem>)args.Result;
                    cbRecords.Items.Clear();
                    cbRecords.Items.AddRange(_records.ToArray());

                    if (cbRecords.Items.Count > 0)
                    {
                        cbRecords.SelectedIndex = 0;
                        tslStatus.Text = $"Selected table: {selectedTable.DisplayName}. Found {_records.Count} sample records.";
                    }
                    else
                    {
                        tslStatus.Text = $"Selected table: {selectedTable.DisplayName}. No records found in environment.";
                    }
                }
            });
        }

        private void cbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isRecordMode = cbMode.SelectedIndex == 0;
            cbRecords.Enabled = isRecordMode;
            lblRecord.Enabled = isRecordMode;
        }

        private void btnRefreshTables_Click(object sender, EventArgs e)
        {
            LoadTables();
        }

        private void tsbCalculate_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                ExecuteMethod(ExecuteCalculation);
                return;
            }
            ExecuteCalculation();
        }

        private void ExecuteCalculation()
        {
            if (Service == null) return;
            if (_analysisService == null)
            {
                _analysisService = new CascadeAnalysisService(Service);
            }

            var selectedTable = cbTables.SelectedItem as EntityMetadataItem;
            if (selectedTable == null)
            {
                MessageBox.Show("Please select a target table to analyze.", "Table Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isRecordMode = cbMode.SelectedIndex == 0;
            Guid? recordId = null;
            string recordName = string.Empty;

            if (isRecordMode)
            {
                var selectedRecord = cbRecords.SelectedItem as RecordLookupItem;
                if (selectedRecord != null)
                {
                    recordId = selectedRecord.Id;
                    recordName = selectedRecord.Name;
                }
            }

            // Parse Action
            CascadeOperation operation = CascadeOperation.Delete;
            switch (cbAction.SelectedIndex)
            {
                case 1: operation = CascadeOperation.Assign; break;
                case 2: operation = CascadeOperation.Share; break;
                case 3: operation = CascadeOperation.Unshare; break;
                case 4: operation = CascadeOperation.Reparent; break;
                case 5: operation = CascadeOperation.Merge; break;
            }

            // Parse Max Depth (1 to 5)
            int maxDepth = cbDepth.SelectedIndex + 1;

            tsbCalculate.Enabled = false;
            tspbProgress.Visible = true;
            tspbProgress.Value = 0;
            tspbProgress.Style = ProgressBarStyle.Blocks;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Simulating cascade impact for {selectedTable.DisplayName} ({operation})...",
                Work = (worker, args) =>
                {
                    args.Result = _analysisService.SimulateBlastRadius(
                        selectedTable.LogicalName,
                        selectedTable.DisplayName,
                        recordId,
                        recordName,
                        operation,
                        maxDepth,
                        (msg, percent) =>
                        {
                            worker.ReportProgress(percent, msg);
                        });
                },
                ProgressChanged = (args) =>
                {
                    tspbProgress.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    tslStatus.Text = args.UserState?.ToString() ?? "Calculating...";
                },
                PostWorkCallBack = (args) =>
                {
                    tsbCalculate.Enabled = true;
                    tspbProgress.Visible = false;

                    if (args.Error != null)
                    {
                        MessageBox.Show($"Simulation error: {args.Error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tslStatus.Text = "Simulation failed.";
                        return;
                    }

                    _lastResult = (CascadeSimulationResult)args.Result;
                    DisplayResults(_lastResult);
                }
            });
        }

        private void DisplayResults(CascadeSimulationResult result)
        {
            // 1. Update KPI Values
            lblKpiTotalRadiusValue.Text = result.TotalBlastRadiusRecords.ToString("N0");
            lblKpiDirectChildrenValue.Text = result.DirectChildrenCount.ToString("N0");
            lblKpiDeepDescendantsValue.Text = result.DeepDescendantsCount.ToString("N0");
            lblKpiRestrictBlockersValue.Text = result.RestrictBlockers.Count.ToString();

            // Restrict Blockers Warning
            if (result.RestrictBlockers.Count > 0)
            {
                pnlKpiRestrictBlockers.BackColor = Color.FromArgb(254, 226, 226);
                lblKpiRestrictBlockersValue.ForeColor = Color.FromArgb(220, 38, 38);
            }
            else
            {
                pnlKpiRestrictBlockers.BackColor = Color.FromArgb(248, 250, 252);
                lblKpiRestrictBlockersValue.ForeColor = Color.FromArgb(15, 23, 42);
            }

            // Timeout Risk Styling
            lblKpiTimeoutRiskValue.Text = result.TimeoutRisk.ToString().ToUpper();
            switch (result.TimeoutRisk)
            {
                case CascadeRiskLevel.CriticalTimeout:
                    pnlKpiTimeoutRisk.BackColor = Color.FromArgb(254, 226, 226);
                    lblKpiTimeoutRiskValue.ForeColor = Color.FromArgb(220, 38, 38);
                    break;
                case CascadeRiskLevel.High:
                    pnlKpiTimeoutRisk.BackColor = Color.FromArgb(255, 237, 213);
                    lblKpiTimeoutRiskValue.ForeColor = Color.FromArgb(194, 65, 12);
                    break;
                case CascadeRiskLevel.Moderate:
                    pnlKpiTimeoutRisk.BackColor = Color.FromArgb(254, 240, 138);
                    lblKpiTimeoutRiskValue.ForeColor = Color.FromArgb(161, 98, 7);
                    break;
                default:
                    pnlKpiTimeoutRisk.BackColor = Color.FromArgb(240, 253, 244);
                    lblKpiTimeoutRiskValue.ForeColor = Color.FromArgb(22, 101, 52);
                    break;
            }

            // POA Impact
            if (result.Operation == CascadeOperation.Share || result.Operation == CascadeOperation.Unshare)
            {
                lblKpiPoaImpactValue.Text = $"+{result.PoaImpact.TotalEstimatedPoaRows:N0}";
                lblKpiPoaImpactValue.ForeColor = result.PoaImpact.TotalEstimatedPoaRows > 1000 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(15, 23, 42);
            }
            else
            {
                lblKpiPoaImpactValue.Text = "N/A";
                lblKpiPoaImpactValue.ForeColor = Color.FromArgb(100, 116, 139);
            }

            // 2. Render Tree with "Impacted Only" Filter
            RenderTree();

            // 3. Render Breakdown Grid with Filter
            ApplyGridFilter();

            // 4. Render Affected Records Tab
            tpAffectedRecords.Text = $"🎯 Affected Records ({result.AffectedRecords.Count})";
            if (result.AffectedRecords.Count > 0)
            {
                pnlNoAffectedRecords.Visible = false;
                dgvAffectedRecords.Visible = true;
                pnlAffectedToolbar.Visible = true;

                // Populate Table Filter Dropdown
                cbAffectedTableFilter.Items.Clear();
                cbAffectedTableFilter.Items.Add($"-- All Tables ({result.AffectedRecords.Count}) --");

                var uniqueTables = result.AffectedRecords
                    .GroupBy(r => r.EntityDisplayName)
                    .Select(g => $"{g.Key} ({g.Count()})")
                    .OrderBy(name => name);

                cbAffectedTableFilter.Items.AddRange(uniqueTables.ToArray());
                cbAffectedTableFilter.SelectedIndex = 0;

                ApplyAffectedGridFilter();
            }
            else
            {
                pnlNoAffectedRecords.Visible = true;
                dgvAffectedRecords.Visible = false;
                pnlAffectedToolbar.Visible = false;
            }

            // 5. Render Restrict Blockers Tab
            tpBlockers.Text = $"🛑 Restrict Delete Blockers ({result.RestrictBlockers.Count})";
            if (result.RestrictBlockers.Count > 0)
            {
                pnlNoBlockers.Visible = false;
                dgvBlockers.Visible = true;
                pnlBlockersToolbar.Visible = true;
                dgvBlockers.DataSource = null;
                dgvBlockers.DataSource = result.RestrictBlockers;
            }
            else
            {
                pnlNoBlockers.Visible = true;
                dgvBlockers.Visible = false;
                pnlBlockersToolbar.Visible = false;
            }

            // 6. Render POA Tab
            if (result.Operation == CascadeOperation.Share || result.Operation == CascadeOperation.Unshare)
            {
                lblPoaDetails.Text = $@"Action: {result.Operation}
Estimated Direct Shares: {result.PoaImpact.EstimatedDirectShares}
Estimated Cascaded Access Rows: {result.PoaImpact.EstimatedCascadeShares:N0}
Total Projected POA Table Insertion: ~{result.PoaImpact.TotalEstimatedPoaRows:N0} rows
Risk Assessment: {result.PoaImpact.RiskLevel}

{result.PoaImpact.SummaryNotes}

Technical Insight:
When record access is shared cascadingly across 1:N relationships, Microsoft Dataverse writes explicit entries into the 'PrincipalObjectAccess' (POA) database table for every child and descendant record. 
Excessive POA bloat causes SQL fragmentation, increases cache invalidations, and degrades general grid query performance across all users.";
            }
            else
            {
                lblPoaDetails.Text = $"POA table inflation applies primarily to 'Share' and 'Unshare' actions.\nCurrent action is '{result.Operation}'.";
            }

            // 7. Populate Recommendations Tab
            txtRecommendations.Clear();
            txtRecommendations.AppendText("========================================================================\r\n");
            txtRecommendations.AppendText($"CASCADE IMPACT PRE-FLIGHT AUDIT: {result.TargetEntityDisplayName} ({result.Operation})\r\n");
            txtRecommendations.AppendText("========================================================================\r\n\r\n");

            foreach (var rec in result.Recommendations)
            {
                txtRecommendations.AppendText($"• {rec}\r\n\r\n");
            }

            txtRecommendations.AppendText($"Estimated Execution Time: ~{result.EstimatedExecutionTimeSeconds} seconds.\r\n");
            txtRecommendations.AppendText($"Max Traversed Cascade Depth: {result.MaxCascadeDepth} level(s).\r\n");

            tslStatus.Text = $"Blast radius calculated: {result.TotalBlastRadiusRecords:N0} total affected records. Risk: {result.TimeoutRisk}.";

            if (result.RestrictBlockers.Count > 0)
            {
                tcResults.SelectedTab = tpBlockers;
            }
            else if (result.AffectedRecords.Count > 0)
            {
                // Select affected records tab or breakdown tab
            }
        }

        private void RenderTree()
        {
            if (_lastResult?.RootNode == null) return;

            tvCascadeHierarchy.BeginUpdate();
            tvCascadeHierarchy.Nodes.Clear();

            bool onlyImpacted = chkTreeImpactedOnly.Checked;
            var rootTreeNode = CreateTreeNode(_lastResult.RootNode, onlyImpacted);

            if (rootTreeNode != null)
            {
                tvCascadeHierarchy.Nodes.Add(rootTreeNode);
                rootTreeNode.Expand();
                foreach (TreeNode child in rootTreeNode.Nodes)
                {
                    child.Expand();
                }
            }
            else if (onlyImpacted)
            {
                tvCascadeHierarchy.Nodes.Add(new TreeNode("✅ No child records are impacted by this action.")
                {
                    ForeColor = Color.FromArgb(22, 101, 52)
                });
            }

            tvCascadeHierarchy.EndUpdate();
        }

        private TreeNode? CreateTreeNode(CascadeTreeNode node, bool onlyImpacted)
        {
            if (onlyImpacted && node.Level > 0 && node.TotalSubtreeRecordCount == 0 && !node.IsRestrictBlocker)
            {
                return null;
            }

            string label;
            if (node.Level == 0)
            {
                label = $"📍 ROOT: {node.EntityDisplayName} ({node.EntityLogicalName}) — [{node.TotalSubtreeRecordCount:N0} affected]";
            }
            else if (node.IsRestrictBlocker)
            {
                label = $"🛑 BLOCKER: {node.EntityDisplayName} [{node.DirectRecordCount} blocking record(s)] — ({node.RelationshipSchemaName})";
            }
            else if (node.DirectRecordCount > 0)
            {
                label = $"📁 {node.EntityDisplayName} ({node.DirectRecordCount:N0} records) — [{node.RelationshipSchemaName}]";
            }
            else
            {
                label = $"↳ {node.EntityDisplayName} (0 records) — [{node.RelationshipSchemaName}]";
            }

            var treeNode = new TreeNode(label)
            {
                Tag = node
            };

            if (node.IsRestrictBlocker)
            {
                treeNode.ForeColor = Color.FromArgb(220, 38, 38);
                treeNode.NodeFont = new Font(tvCascadeHierarchy.Font, FontStyle.Bold);
            }
            else if (node.DirectRecordCount > 0)
            {
                treeNode.ForeColor = Color.FromArgb(37, 99, 235);
                treeNode.NodeFont = new Font(tvCascadeHierarchy.Font, FontStyle.Bold);
            }
            else
            {
                treeNode.ForeColor = Color.FromArgb(100, 116, 139);
            }

            // Add sample affected record nodes under this table node for drill-down!
            if (node.SampleRecords != null && node.SampleRecords.Count > 0)
            {
                foreach (var rec in node.SampleRecords)
                {
                    var recNode = new TreeNode($"📄 {rec.RecordName} [{rec.RecordId}]")
                    {
                        Tag = rec,
                        ForeColor = Color.FromArgb(51, 65, 85)
                    };
                    treeNode.Nodes.Add(recNode);
                }
            }

            foreach (var child in node.Children)
            {
                var childTreeNode = CreateTreeNode(child, onlyImpacted);
                if (childTreeNode != null)
                {
                    treeNode.Nodes.Add(childTreeNode);
                }
            }

            return treeNode;
        }

        private void ApplyGridFilter()
        {
            if (_lastResult == null) return;

            var filtered = _lastResult.BreakdownRows.AsEnumerable();

            // Filter by Dropdown Mode
            switch (cbGridFilter.SelectedIndex)
            {
                case 0: // Impacted Only (>0 or Restrict)
                    filtered = filtered.Where(r => r.AffectedCount > 0 || r.RiskBadge.Contains("BLOCKS"));
                    break;
                case 2: // Restrict Rules Only
                    filtered = filtered.Where(r => r.CascadeBehavior.Contains("Restrict"));
                    break;
                case 3: // Cascade Rules Only
                    filtered = filtered.Where(r => r.CascadeBehavior.Contains("Cascade"));
                    break;
            }

            // Filter by Search Box
            string searchText = txtGridSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(r =>
                    r.ChildDisplayName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.ChildEntity.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.RelationshipSchema.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = filtered.ToList();
            dgvBreakdown.DataSource = null;
            dgvBreakdown.DataSource = list;

            lblGridCounter.Text = $"Showing {list.Count} of {_lastResult.BreakdownRows.Count} relationships";
            ColorizeBreakdownGrid();
        }

        private void ApplyAffectedGridFilter()
        {
            if (_lastResult == null || _lastResult.AffectedRecords == null) return;

            var filtered = _lastResult.AffectedRecords.AsEnumerable();

            // Filter by Selected Table Dropdown
            if (cbAffectedTableFilter.SelectedIndex > 0 && cbAffectedTableFilter.SelectedItem != null)
            {
                string sel = cbAffectedTableFilter.SelectedItem.ToString();
                int parenIdx = sel.LastIndexOf('(');
                string tableName = parenIdx > 0 ? sel.Substring(0, parenIdx).Trim() : sel.Trim();
                filtered = filtered.Where(r => r.EntityDisplayName.Equals(tableName, StringComparison.OrdinalIgnoreCase));
            }

            // Filter by Search Text
            string search = txtAffectedSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(r =>
                    r.RecordName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.RecordId.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.EntityDisplayName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    r.RelationshipSchemaName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var list = filtered.ToList();
            dgvAffectedRecords.DataSource = null;
            dgvAffectedRecords.DataSource = list;

            lblAffectedCounter.Text = $"Showing {list.Count} of {_lastResult.AffectedRecords.Count} records";
        }

        private void ColorizeBreakdownGrid()
        {
            foreach (DataGridViewRow row in dgvBreakdown.Rows)
            {
                var risk = row.Cells[6].Value?.ToString() ?? string.Empty;
                var countVal = row.Cells[5].Value;
                int count = countVal != null ? Convert.ToInt32(countVal) : 0;

                if (risk.Contains("BLOCKS"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
                else if (count > 500)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                }
                else if (count > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(29, 78, 216);
                }
            }
        }

        private void chkTreeImpactedOnly_CheckedChanged(object sender, EventArgs e)
        {
            RenderTree();
        }

        private void btnTreeExpand_Click(object sender, EventArgs e)
        {
            tvCascadeHierarchy.ExpandAll();
        }

        private void btnTreeCollapse_Click(object sender, EventArgs e)
        {
            tvCascadeHierarchy.CollapseAll();
            if (tvCascadeHierarchy.Nodes.Count > 0)
            {
                tvCascadeHierarchy.Nodes[0].Expand();
            }
        }

        private void cbGridFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyGridFilter();
        }

        private void txtGridSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyGridFilter();
        }

        private void cbAffectedTableFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyAffectedGridFilter();
        }

        private void txtAffectedSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyAffectedGridFilter();
        }

        private void dgvBreakdown_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _lastResult == null) return;
            var row = dgvBreakdown.Rows[e.RowIndex].DataBoundItem as RelationshipBreakdownRow;
            if (row != null && row.AffectedCount > 0)
            {
                // Switch to Affected Records tab and filter by this table
                tcResults.SelectedTab = tpAffectedRecords;
                for (int i = 0; i < cbAffectedTableFilter.Items.Count; i++)
                {
                    if (cbAffectedTableFilter.Items[i].ToString().StartsWith(row.ChildDisplayName, StringComparison.OrdinalIgnoreCase))
                    {
                        cbAffectedTableFilter.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void btnCopySelectedRecordId_Click(object sender, EventArgs e)
        {
            if (dgvAffectedRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the grid first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dgvAffectedRecords.SelectedRows[0].DataBoundItem as AffectedRecordItem;
            if (item != null)
            {
                Clipboard.SetText(item.RecordId.ToString());
                tslStatus.Text = $"Copied Record ID to clipboard: {item.RecordId}";
                MessageBox.Show($"Copied Record ID to clipboard:\r\n\r\nTable: {item.EntityDisplayName}\r\nName: {item.RecordName}\r\nID: {item.RecordId}", "Record ID Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCopyAllAffectedIds_Click(object sender, EventArgs e)
        {
            if (_lastResult == null || _lastResult.AffectedRecords.Count == 0) return;

            var sb = new StringBuilder();
            sb.AppendLine("Level\tTable\tRecord Name\tRecord ID\tLookup Column\tRelationship\tCascade Action");
            foreach (var rec in _lastResult.AffectedRecords)
            {
                sb.AppendLine($"{rec.Level}\t{rec.EntityDisplayName}\t{rec.RecordName}\t{rec.RecordId}\t{rec.LookupAttributeName}\t{rec.RelationshipSchemaName}\t{rec.ActionImpact}");
            }

            Clipboard.SetText(sb.ToString());
            tslStatus.Text = $"Copied {_lastResult.AffectedRecords.Count} affected record ID(s) to clipboard.";
            MessageBox.Show($"Copied {_lastResult.AffectedRecords.Count} affected record ID(s) to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOpenRecordInBrowser_Click(object sender, EventArgs e)
        {
            if (dgvAffectedRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record from the grid first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dgvAffectedRecords.SelectedRows[0].DataBoundItem as AffectedRecordItem;
            if (item != null)
            {
                OpenRecordInBrowser(item.EntityLogicalName, item.RecordId);
            }
        }

        private void dgvAffectedRecords_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvAffectedRecords.Rows[e.RowIndex].DataBoundItem as AffectedRecordItem;
            if (item != null)
            {
                OpenRecordInBrowser(item.EntityLogicalName, item.RecordId);
            }
        }

        private void OpenRecordInBrowser(string entityLogicalName, Guid recordId)
        {
            try
            {
                string baseUrl = ConnectionDetail?.WebApplicationUrl ?? ConnectionDetail?.ServerName ?? string.Empty;
                if (!string.IsNullOrEmpty(baseUrl))
                {
                    if (!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                        !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        baseUrl = "https://" + baseUrl;
                    }

                    string fullUrl = $"{baseUrl.TrimEnd('/')}/main.aspx?etn={entityLogicalName}&id={recordId}&pagetype=entityrecord";
                    Process.Start(new ProcessStartInfo(fullUrl) { UseShellExecute = true });
                    tslStatus.Text = $"Opened record in browser: {recordId}";
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open browser: {ex.Message}", "Browser Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show($"Record Details:\r\n\r\nEntity: {entityLogicalName}\r\nRecord ID: {recordId}", "Record Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tvCascadeHierarchy_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is AffectedRecordItem rec)
            {
                tslStatus.Text = $"Selected Record: {rec.RecordName} [{rec.RecordId}] | Table: {rec.EntityDisplayName} ({rec.EntityLogicalName})";
            }
            else if (e.Node?.Tag is CascadeTreeNode node)
            {
                tslStatus.Text = $"Selected Node: {node.EntityDisplayName} ({node.EntityLogicalName}) | Direct Records: {node.DirectRecordCount:N0} | Total Subtree: {node.TotalSubtreeRecordCount:N0}";
            }
        }

        private void btnCopyBlockerIds_Click(object sender, EventArgs e)
        {
            if (_lastResult == null || _lastResult.RestrictBlockers.Count == 0) return;

            var sb = new StringBuilder();
            sb.AppendLine("Table\tRecord Name\tRecord ID\tLookup Column\tRelationship");
            foreach (var b in _lastResult.RestrictBlockers)
            {
                sb.AppendLine($"{b.ChildEntityDisplayName}\t{b.ChildRecordName}\t{b.ChildRecordId}\t{b.LookupAttributeName}\t{b.RelationshipSchemaName}");
            }

            Clipboard.SetText(sb.ToString());
            MessageBox.Show($"Copied {_lastResult.RestrictBlockers.Count} blocking record ID(s) to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvBlockers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _lastResult == null) return;
            if (e.RowIndex < _lastResult.RestrictBlockers.Count)
            {
                var blocker = _lastResult.RestrictBlockers[e.RowIndex];
                OpenRecordInBrowser(blocker.ChildEntity, blocker.ChildRecordId);
            }
        }

        private void tsmiExportHtml_Click(object sender, EventArgs e)
        {
            if (_lastResult == null)
            {
                MessageBox.Show("Please run a simulation first before exporting.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "HTML Report (*.html)|*.html";
                sfd.FileName = $"CascadeImpactReport_{_lastResult.TargetEntityLogicalName}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    CascadeReportExportService.ExportToHtml(_lastResult, sfd.FileName);
                    MessageBox.Show($"Report exported successfully to:\r\n{sfd.FileName}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
        }

        private void tsmiExportCsv_Click(object sender, EventArgs e)
        {
            if (_lastResult == null)
            {
                MessageBox.Show("Please run a simulation first before exporting.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = $"CascadeImpact_{_lastResult.TargetEntityLogicalName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    CascadeReportExportService.ExportToCsv(_lastResult, sfd.FileName);
                    MessageBox.Show($"CSV breakdown exported successfully to:\r\n{sfd.FileName}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://www.linkedin.com/in/apoorv-gupta-298825185/") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open LinkedIn profile: " + ex.Message, "LinkedIn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/sponsors/apoorvgupta1709") { UseShellExecute = true });
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }
    }
}
