using System;
using System.Collections.Generic;
using Microsoft.Xrm.Sdk.Metadata;

namespace CascadeImpactAnalyzer.Models
{
    public enum CascadeOperation
    {
        Delete,
        Assign,
        Share,
        Unshare,
        Reparent,
        Merge
    }

    public enum CascadeRiskLevel
    {
        Safe,
        Moderate,
        High,
        CriticalTimeout
    }

    public class EntityMetadataItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string PrimaryIdAttribute { get; set; } = string.Empty;
        public string PrimaryNameAttribute { get; set; } = string.Empty;
        public bool IsCustomEntity { get; set; }

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(DisplayName) || DisplayName.Equals(LogicalName, StringComparison.OrdinalIgnoreCase))
            {
                return LogicalName;
            }
            return $"{DisplayName} ({LogicalName})";
        }
    }

    public class RecordLookupItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LogicalName { get; set; } = string.Empty;

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return $"{LogicalName} [{Id}]";
            }
            return $"{Name} ({Id.ToString().Substring(0, 8)}...)";
        }
    }

    public class CascadeRelationshipInfo
    {
        public string SchemaName { get; set; } = string.Empty;
        public string ReferencingEntity { get; set; } = string.Empty;
        public string ReferencingEntityDisplayName { get; set; } = string.Empty;
        public string ReferencingAttribute { get; set; } = string.Empty;
        public string ReferencedEntity { get; set; } = string.Empty;
        public string ReferencedAttribute { get; set; } = string.Empty;
        public CascadeType? CascadeDelete { get; set; }
        public CascadeType? CascadeAssign { get; set; }
        public CascadeType? CascadeShare { get; set; }
        public CascadeType? CascadeUnshare { get; set; }
        public CascadeType? CascadeReparent { get; set; }
        public CascadeType? CascadeMerge { get; set; }
        public bool IsCustomRelationship { get; set; }

        public CascadeType? GetRuleForOperation(CascadeOperation operation)
        {
            switch (operation)
            {
                case CascadeOperation.Delete: return CascadeDelete;
                case CascadeOperation.Assign: return CascadeAssign;
                case CascadeOperation.Share: return CascadeShare;
                case CascadeOperation.Unshare: return CascadeUnshare;
                case CascadeOperation.Reparent: return CascadeReparent;
                case CascadeOperation.Merge: return CascadeMerge;
                default: return CascadeType.NoCascade;
            }
        }

        public bool WillCascadeForOperation(CascadeOperation operation)
        {
            var rule = GetRuleForOperation(operation);
            if (!rule.HasValue) return false;

            switch (operation)
            {
                case CascadeOperation.Delete:
                    return rule.Value == CascadeType.Cascade;
                case CascadeOperation.Assign:
                case CascadeOperation.Share:
                case CascadeOperation.Unshare:
                case CascadeOperation.Reparent:
                case CascadeOperation.Merge:
                    return rule.Value == CascadeType.Cascade ||
                           rule.Value == CascadeType.Active ||
                           rule.Value == CascadeType.UserOwned;
                default:
                    return false;
            }
        }
    }

    public class CascadeTreeNode
    {
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public string RelationshipSchemaName { get; set; } = string.Empty;
        public string LookupAttributeName { get; set; } = string.Empty;
        public int Level { get; set; }
        public CascadeType CascadeBehavior { get; set; }
        public int DirectRecordCount { get; set; }
        public int TotalSubtreeRecordCount { get; set; }
        public bool IsRestrictBlocker { get; set; }
        public List<CascadeTreeNode> Children { get; set; } = new List<CascadeTreeNode>();
        public List<AffectedRecordItem> SampleRecords { get; set; } = new List<AffectedRecordItem>();
    }

    public class AffectedRecordItem
    {
        public int Level { get; set; }
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public Guid RecordId { get; set; }
        public string RecordName { get; set; } = string.Empty;
        public string LookupAttributeName { get; set; } = string.Empty;
        public string RelationshipSchemaName { get; set; } = string.Empty;
        public string CascadeBehavior { get; set; } = string.Empty;
        public string ActionImpact { get; set; } = string.Empty;
    }

    public class BlockingRecordItem
    {
        public string ParentEntity { get; set; } = string.Empty;
        public Guid ParentRecordId { get; set; }
        public string ChildEntity { get; set; } = string.Empty;
        public string ChildEntityDisplayName { get; set; } = string.Empty;
        public Guid ChildRecordId { get; set; }
        public string ChildRecordName { get; set; } = string.Empty;
        public string LookupAttributeName { get; set; } = string.Empty;
        public string RelationshipSchemaName { get; set; } = string.Empty;
    }

    public class PoaImpactInfo
    {
        public int DirectPrincipalsCount { get; set; }
        public int EstimatedDirectShares { get; set; }
        public int EstimatedCascadeShares { get; set; }
        public int TotalEstimatedPoaRows { get; set; }
        public CascadeRiskLevel RiskLevel { get; set; }
        public string SummaryNotes { get; set; } = string.Empty;
    }

    public class RelationshipBreakdownRow
    {
        public string ChildEntity { get; set; } = string.Empty;
        public string ChildDisplayName { get; set; } = string.Empty;
        public string RelationshipSchema { get; set; } = string.Empty;
        public string LookupAttribute { get; set; } = string.Empty;
        public int Level { get; set; }
        public string CascadeBehavior { get; set; } = string.Empty;
        public int AffectedCount { get; set; }
        public string RiskBadge { get; set; } = string.Empty;
        public string ActionTypeImpact { get; set; } = string.Empty;
    }

    public class CascadeSimulationResult
    {
        public string TargetEntityLogicalName { get; set; } = string.Empty;
        public string TargetEntityDisplayName { get; set; } = string.Empty;
        public Guid? TargetRecordId { get; set; }
        public string TargetRecordName { get; set; } = string.Empty;
        public CascadeOperation Operation { get; set; }
        public int TotalBlastRadiusRecords { get; set; }
        public int DirectChildrenCount { get; set; }
        public int DeepDescendantsCount { get; set; }
        public int MaxCascadeDepth { get; set; }
        public CascadeRiskLevel TimeoutRisk { get; set; }
        public int EstimatedExecutionTimeSeconds { get; set; }
        public List<BlockingRecordItem> RestrictBlockers { get; set; } = new List<BlockingRecordItem>();
        public List<AffectedRecordItem> AffectedRecords { get; set; } = new List<AffectedRecordItem>();
        public PoaImpactInfo PoaImpact { get; set; } = new PoaImpactInfo();
        public CascadeTreeNode? RootNode { get; set; }
        public List<RelationshipBreakdownRow> BreakdownRows { get; set; } = new List<RelationshipBreakdownRow>();
        public List<string> Recommendations { get; set; } = new List<string>();
    }
}
