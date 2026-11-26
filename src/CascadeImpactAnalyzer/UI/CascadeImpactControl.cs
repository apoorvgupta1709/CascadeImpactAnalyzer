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

            // Setup Blockers Grid
            dgvBlockers.Columns.Clear();
            dgvBlockers.AutoGenerateColumns = false;

            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Blocking Child Table", DataPropertyName = "ChildEntityDisplayName", FillWeight = 80 });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Blocking Record Name", DataPropertyName = "ChildRecordName", FillWeight = 110 });
            dgvBlockers.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Record ID (GUID)", DataPropertyName = "ChildRecordId", FillWeight = 90 });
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

            // 4. Render Restrict Blockers Tab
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

            // 5. Render POA Tab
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

            // 6. Populate Recommendations Tab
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

        private void tvCascadeHierarchy_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is CascadeTreeNode node)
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
                MessageBox.Show($"Blocking Record Details:\r\n\r\nEntity: {blocker.ChildEntityDisplayName} ({blocker.ChildEntity})\r\nRecord Name: {blocker.ChildRecordName}\r\nRecord ID: {blocker.ChildRecordId}\r\nLookup Column: {blocker.LookupAttributeName}\r\nRelationship: {blocker.RelationshipSchemaName}\r\n\r\nResolution: To permit deletion of the parent, delete or re-assign this child record first.", "RestrictDelete Blocker Inspector", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
