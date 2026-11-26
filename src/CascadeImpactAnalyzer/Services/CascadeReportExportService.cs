using System;
using System.IO;
using System.Text;
using CascadeImpactAnalyzer.Models;

namespace CascadeImpactAnalyzer.Services
{
    public static class CascadeReportExportService
    {
        public static void ExportToCsv(CascadeSimulationResult result, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Level,Child Entity,Child Display Name,Relationship Schema,Lookup Attribute,Cascade Rule,Affected Records,Risk Assessment,Operation Impact");

            foreach (var row in result.BreakdownRows)
            {
                sb.AppendLine($"\"{row.Level}\",\"{EscapeCsv(row.ChildEntity)}\",\"{EscapeCsv(row.ChildDisplayName)}\",\"{EscapeCsv(row.RelationshipSchema)}\",\"{EscapeCsv(row.LookupAttribute)}\",\"{EscapeCsv(row.CascadeBehavior)}\",\"{row.AffectedCount}\",\"{EscapeCsv(row.RiskBadge)}\",\"{EscapeCsv(row.ActionTypeImpact)}\"");
            }

            if (result.AffectedRecords != null && result.AffectedRecords.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("=== AFFECTED RECORDS DETAIL ===");
                sb.AppendLine("Level,Child Table,Logical Name,Record Name,Record ID,Lookup Column,Relationship Schema,Cascade Action");
                foreach (var rec in result.AffectedRecords)
                {
                    sb.AppendLine($"\"{rec.Level}\",\"{EscapeCsv(rec.EntityDisplayName)}\",\"{EscapeCsv(rec.EntityLogicalName)}\",\"{EscapeCsv(rec.RecordName)}\",\"{rec.RecordId}\",\"{EscapeCsv(rec.LookupAttributeName)}\",\"{EscapeCsv(rec.RelationshipSchemaName)}\",\"{EscapeCsv(rec.ActionImpact)}\"");
                }
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportToHtml(CascadeSimulationResult result, string filePath)
        {
            var sb = new StringBuilder();
            string riskColor = result.TimeoutRisk == CascadeRiskLevel.CriticalTimeout ? "#ef4444" :
                               (result.TimeoutRisk == CascadeRiskLevel.High ? "#f97316" :
                               (result.TimeoutRisk == CascadeRiskLevel.Moderate ? "#eab308" : "#10b981"));

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine("<title>Cascade Blast Radius Pre-Flight Audit Report</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #1e293b; margin: 0; padding: 24px; }");
            sb.AppendLine(".container { max-width: 1100px; margin: 0 auto; background: #ffffff; border-radius: 12px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); padding: 32px; border: 1px solid #e2e8f0; }");
            sb.AppendLine(".header { border-bottom: 2px solid #e2e8f0; padding-bottom: 20px; margin-bottom: 24px; }");
            sb.AppendLine(".badge { display: inline-block; padding: 4px 12px; border-radius: 9999px; font-size: 13px; font-weight: 600; color: #fff; }");
            sb.AppendLine(".kpi-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 28px; }");
            sb.AppendLine(".kpi-card { background: #f1f5f9; padding: 16px; border-radius: 8px; border-left: 4px solid #3b82f6; }");
            sb.AppendLine(".kpi-val { font-size: 26px; font-weight: bold; margin-top: 4px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 16px; font-size: 14px; }");
            sb.AppendLine("th, td { text-align: left; padding: 10px 12px; border-bottom: 1px solid #e2e8f0; }");
            sb.AppendLine("th { background-color: #f8fafc; font-weight: 600; color: #475569; }");
            sb.AppendLine(".recommendation { background: #eff6ff; border-left: 4px solid #3b82f6; padding: 12px 16px; margin: 8px 0; border-radius: 4px; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");
            sb.AppendLine("<div class='header'>");
            sb.AppendLine($"<h1>💥 Cascade Blast Radius Pre-Flight Audit Report</h1>");
            sb.AppendLine($"<p>Target Table: <strong>{result.TargetEntityDisplayName} ({result.TargetEntityLogicalName})</strong> | Operation: <strong>{result.Operation.ToString().ToUpper()}</strong> | Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
            if (result.TargetRecordId.HasValue)
            {
                sb.AppendLine($"<p>Target Record: <strong>{result.TargetRecordName}</strong> (<code>{result.TargetRecordId}</code>)</p>");
            }
            sb.AppendLine($"<p>Risk Evaluation: <span class='badge' style='background-color:{riskColor};'>{result.TimeoutRisk}</span></p>");
            sb.AppendLine("</div>");

            sb.AppendLine("<div class='kpi-grid'>");
            sb.AppendLine($"<div class='kpi-card'><div>Total Blast Radius</div><div class='kpi-val'>{result.TotalBlastRadiusRecords:N0}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div>Direct Children</div><div class='kpi-val'>{result.DirectChildrenCount:N0}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div>Deep Descendants</div><div class='kpi-val'>{result.DeepDescendantsCount:N0}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div>Restrict Blockers</div><div class='kpi-val'>{result.RestrictBlockers.Count}</div></div>");
            sb.AppendLine("</div>");

            if (result.Recommendations.Count > 0)
            {
                sb.AppendLine("<h2>Key Recommendations & Safety Advice</h2>");
                foreach (var rec in result.Recommendations)
                {
                    sb.AppendLine($"<div class='recommendation'>{rec}</div>");
                }
            }

            sb.AppendLine("<h2>Cascade Relationship Breakdown</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr><th>Level</th><th>Child Entity</th><th>Relationship</th><th>Lookup Column</th><th>Rule</th><th>Affected Count</th><th>Risk</th></tr></thead>");
            sb.AppendLine("<tbody>");
            foreach (var row in result.BreakdownRows)
            {
                sb.AppendLine($"<tr><td>{row.Level}</td><td><strong>{row.ChildDisplayName}</strong> ({row.ChildEntity})</td><td><code>{row.RelationshipSchema}</code></td><td>{row.LookupAttribute}</td><td>{row.CascadeBehavior}</td><td><strong>{row.AffectedCount:N0}</strong></td><td>{row.RiskBadge}</td></tr>");
            }
            sb.AppendLine("</tbody></table>");

            if (result.AffectedRecords != null && result.AffectedRecords.Count > 0)
            {
                sb.AppendLine("<h2>Affected Records Inspector (Exact Record IDs)</h2>");
                sb.AppendLine("<table>");
                sb.AppendLine("<thead><tr><th>Level</th><th>Child Table</th><th>Record Name</th><th>Record ID (GUID)</th><th>Lookup Column</th><th>Relationship Schema</th><th>Action Impact</th></tr></thead>");
                sb.AppendLine("<tbody>");
                foreach (var rec in result.AffectedRecords)
                {
                    sb.AppendLine($"<tr><td>{rec.Level}</td><td><strong>{rec.EntityDisplayName}</strong> ({rec.EntityLogicalName})</td><td>{rec.RecordName}</td><td><code>{rec.RecordId}</code></td><td>{rec.LookupAttributeName}</td><td><code>{rec.RelationshipSchemaName}</code></td><td>{rec.ActionImpact}</td></tr>");
                }
                sb.AppendLine("</tbody></table>");
            }

            sb.AppendLine("</div>");
            sb.AppendLine("</body></html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\"", "\"\"");
        }
    }
}
