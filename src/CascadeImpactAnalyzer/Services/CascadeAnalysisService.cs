using System;
using System.Collections.Generic;
using System.Linq;
using CascadeImpactAnalyzer.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;

namespace CascadeImpactAnalyzer.Services
{
    public class CascadeAnalysisService
    {
        private readonly IOrganizationService _service;
        private readonly Dictionary<string, EntityMetadata> _entityMetadataCache = new Dictionary<string, EntityMetadata>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<CascadeRelationshipInfo>> _relationshipCache = new Dictionary<string, List<CascadeRelationshipInfo>>(StringComparer.OrdinalIgnoreCase);

        public CascadeAnalysisService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<EntityMetadataItem> RetrieveAllEntities()
        {
            var request = new RetrieveAllEntitiesRequest
            {
                EntityFilters = EntityFilters.Entity,
                RetrieveAsIfPublished = true
            };

            var response = (RetrieveAllEntitiesResponse)_service.Execute(request);
            var result = new List<EntityMetadataItem>();

            foreach (var meta in response.EntityMetadata)
            {
                if (meta.IsIntersect.GetValueOrDefault(false)) continue;

                _entityMetadataCache[meta.LogicalName] = meta;

                var displayName = meta.DisplayName?.UserLocalizedLabel?.Label ?? meta.SchemaName ?? meta.LogicalName;

                result.Add(new EntityMetadataItem
                {
                    LogicalName = meta.LogicalName,
                    DisplayName = displayName,
                    PrimaryIdAttribute = meta.PrimaryIdAttribute ?? $"{meta.LogicalName}id",
                    PrimaryNameAttribute = meta.PrimaryNameAttribute ?? "name",
                    IsCustomEntity = meta.IsCustomEntity.GetValueOrDefault(false)
                });
            }

            return result.OrderBy(e => e.DisplayName).ToList();
        }

        public EntityMetadata? GetEntityMetadata(string entityLogicalName)
        {
            if (_entityMetadataCache.TryGetValue(entityLogicalName, out var cached))
            {
                return cached;
            }

            var request = new RetrieveEntityRequest
            {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Entity,
                RetrieveAsIfPublished = true
            };

            try
            {
                var response = (RetrieveEntityResponse)_service.Execute(request);
                _entityMetadataCache[entityLogicalName] = response.EntityMetadata;
                return response.EntityMetadata;
            }
            catch
            {
                return null;
            }
        }

        public List<CascadeRelationshipInfo> RetrieveOneToManyRelationships(string entityLogicalName)
        {
            if (_relationshipCache.TryGetValue(entityLogicalName, out var cached))
            {
                return cached;
            }

            var request = new RetrieveEntityRequest
            {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Relationships,
                RetrieveAsIfPublished = true
            };

            var response = (RetrieveEntityResponse)_service.Execute(request);
            var list = new List<CascadeRelationshipInfo>();

            if (response.EntityMetadata.OneToManyRelationships != null)
            {
                foreach (var rel in response.EntityMetadata.OneToManyRelationships)
                {
                    if (rel.CascadeConfiguration == null) continue;

                    string referencingDisplayName = rel.ReferencingEntity;
                    var refMeta = GetEntityMetadata(rel.ReferencingEntity);
                    if (refMeta?.DisplayName?.UserLocalizedLabel?.Label != null)
                    {
                        referencingDisplayName = refMeta.DisplayName.UserLocalizedLabel.Label;
                    }

                    list.Add(new CascadeRelationshipInfo
                    {
                        SchemaName = rel.SchemaName,
                        ReferencedEntity = rel.ReferencedEntity,
                        ReferencedAttribute = rel.ReferencedAttribute,
                        ReferencingEntity = rel.ReferencingEntity,
                        ReferencingEntityDisplayName = referencingDisplayName,
                        ReferencingAttribute = rel.ReferencingAttribute,
                        CascadeDelete = rel.CascadeConfiguration.Delete,
                        CascadeAssign = rel.CascadeConfiguration.Assign,
                        CascadeShare = rel.CascadeConfiguration.Share,
                        CascadeUnshare = rel.CascadeConfiguration.Unshare,
                        CascadeReparent = rel.CascadeConfiguration.Reparent,
                        CascadeMerge = rel.CascadeConfiguration.Merge,
                        IsCustomRelationship = rel.IsCustomRelationship.GetValueOrDefault(false)
                    });
                }
            }

            _relationshipCache[entityLogicalName] = list;
            return list;
        }

        public List<RecordLookupItem> RetrieveRecentRecords(string entityLogicalName, string primaryNameAttr, string primaryIdAttr, int count = 50)
        {
            var list = new List<RecordLookupItem>();
            try
            {
                var query = new QueryExpression(entityLogicalName)
                {
                    ColumnSet = new ColumnSet(primaryNameAttr, primaryIdAttr),
                    TopCount = count
                };

                query.Orders.Add(new OrderExpression("modifiedon", OrderType.Descending));

                var results = _service.RetrieveMultiple(query);
                foreach (var entity in results.Entities)
                {
                    string name = entity.Contains(primaryNameAttr) ? entity[primaryNameAttr]?.ToString() ?? string.Empty : string.Empty;
                    list.Add(new RecordLookupItem
                    {
                        Id = entity.Id,
                        Name = name,
                        LogicalName = entityLogicalName
                    });
                }
            }
            catch
            {
                // Fallback without modifiedon order
                try
                {
                    var query = new QueryExpression(entityLogicalName)
                    {
                        ColumnSet = new ColumnSet(primaryNameAttr, primaryIdAttr),
                        TopCount = count
                    };
                    var results = _service.RetrieveMultiple(query);
                    foreach (var entity in results.Entities)
                    {
                        string name = entity.Contains(primaryNameAttr) ? entity[primaryNameAttr]?.ToString() ?? string.Empty : string.Empty;
                        list.Add(new RecordLookupItem
                        {
                            Id = entity.Id,
                            Name = name,
                            LogicalName = entityLogicalName
                        });
                    }
                }
                catch
                {
                    // Ignore query failure
                }
            }

            return list;
        }

        public int QueryRecordCount(string referencingEntity, string referencingAttribute, Guid parentId)
        {
            try
            {
                string fetchXml = $@"
                <fetch aggregate='true'>
                  <entity name='{referencingEntity}'>
                    <attribute name='{referencingAttribute}' aggregate='count' alias='record_count' />
                    <filter>
                      <condition attribute='{referencingAttribute}' operator='eq' value='{parentId}' />
                    </filter>
                  </entity>
                </fetch>";

                var result = _service.RetrieveMultiple(new FetchExpression(fetchXml));
                if (result.Entities.Count > 0 && result.Entities[0].Contains("record_count"))
                {
                    var aliasedValue = result.Entities[0]["record_count"] as AliasedValue;
                    if (aliasedValue != null && aliasedValue.Value != null)
                    {
                        return Convert.ToInt32(aliasedValue.Value);
                    }
                }
            }
            catch
            {
                // Fallback using QueryExpression
                try
                {
                    var query = new QueryExpression(referencingEntity)
                    {
                        ColumnSet = new ColumnSet(referencingAttribute),
                        Criteria = new FilterExpression
                        {
                            Conditions = { new ConditionExpression(referencingAttribute, ConditionOperator.Equal, parentId) }
                        },
                        PageInfo = new PagingInfo { PageNumber = 1, Count = 5000, ReturnTotalRecordCount = true }
                    };
                    var res = _service.RetrieveMultiple(query);
                    return res.TotalRecordCount > 0 ? res.TotalRecordCount : res.Entities.Count;
                }
                catch
                {
                    return 0;
                }
            }

            return 0;
        }

        public string GetRecordDisplayName(Entity entity, string primaryNameAttr)
        {
            if (entity.Contains(primaryNameAttr) && entity[primaryNameAttr] != null && !string.IsNullOrWhiteSpace(entity[primaryNameAttr].ToString()))
            {
                return entity[primaryNameAttr].ToString();
            }
            if (entity.Contains("line1") && entity["line1"] != null)
            {
                return entity["line1"].ToString();
            }
            if (entity.Contains("subject") && entity["subject"] != null)
            {
                return entity["subject"].ToString();
            }
            if (entity.Contains("title") && entity["title"] != null)
            {
                return entity["title"].ToString();
            }
            if (entity.Contains("name") && entity["name"] != null)
            {
                return entity["name"].ToString();
            }
            return entity.Id.ToString();
        }

        public List<Entity> RetrieveChildRecordsSample(string referencingEntity, string referencingAttribute, Guid parentId, int limit = 50)
        {
            try
            {
                var meta = GetEntityMetadata(referencingEntity);
                string nameAttr = meta?.PrimaryNameAttribute ?? "name";
                string idAttr = meta?.PrimaryIdAttribute ?? $"{referencingEntity}id";

                var query = new QueryExpression(referencingEntity)
                {
                    ColumnSet = new ColumnSet(idAttr, nameAttr, referencingAttribute),
                    Criteria = new FilterExpression
                    {
                        Conditions = { new ConditionExpression(referencingAttribute, ConditionOperator.Equal, parentId) }
                    },
                    TopCount = limit
                };

                return _service.RetrieveMultiple(query).Entities.ToList();
            }
            catch
            {
                try
                {
                    var query = new QueryExpression(referencingEntity)
                    {
                        ColumnSet = new ColumnSet(true),
                        Criteria = new FilterExpression
                        {
                            Conditions = { new ConditionExpression(referencingAttribute, ConditionOperator.Equal, parentId) }
                        },
                        TopCount = limit
                    };
                    return _service.RetrieveMultiple(query).Entities.ToList();
                }
                catch
                {
                    return new List<Entity>();
                }
            }
        }

        public CascadeSimulationResult SimulateBlastRadius(
            string entityLogicalName,
            string entityDisplayName,
            Guid? recordId,
            string recordName,
            CascadeOperation operation,
            int maxDepth,
            Action<string, int>? progressCallback = null)
        {
            var result = new CascadeSimulationResult
            {
                TargetEntityLogicalName = entityLogicalName,
                TargetEntityDisplayName = entityDisplayName,
                TargetRecordId = recordId,
                TargetRecordName = recordName,
                Operation = operation,
                MaxCascadeDepth = maxDepth
            };

            var rootNode = new CascadeTreeNode
            {
                EntityLogicalName = entityLogicalName,
                EntityDisplayName = entityDisplayName,
                Level = 0,
                RelationshipSchemaName = "Root",
                CascadeBehavior = CascadeType.Cascade,
                DirectRecordCount = recordId.HasValue ? 1 : 0
            };

            result.RootNode = rootNode;

            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { entityLogicalName };
            int totalBlastRadius = 0;
            int directChildren = 0;
            int deepDescendants = 0;

            progressCallback?.Invoke($"Analyzing 1:N relationships for {entityDisplayName}...", 10);

            // Level 1 relationships
            var level1Rels = RetrieveOneToManyRelationships(entityLogicalName);

            int currentRelIndex = 0;
            int totalRels = level1Rels.Count;

            foreach (var rel in level1Rels)
            {
                currentRelIndex++;
                int progressPercent = 10 + (int)((currentRelIndex / (double)Math.Max(1, totalRels)) * 60);
                progressCallback?.Invoke($"Checking {rel.ReferencingEntity} ({rel.SchemaName})...", progressPercent);

                var rule = rel.GetRuleForOperation(operation);
                bool willCascade = rel.WillCascadeForOperation(operation);
                bool isRestrict = (operation == CascadeOperation.Delete && rule.HasValue && rule.Value == CascadeType.Restrict);

                int childCount = 0;
                List<Entity> sampleRecords = new List<Entity>();

                if (recordId.HasValue && (willCascade || isRestrict))
                {
                    childCount = QueryRecordCount(rel.ReferencingEntity, rel.ReferencingAttribute, recordId.Value);
                    if (childCount > 0)
                    {
                        sampleRecords = RetrieveChildRecordsSample(rel.ReferencingEntity, rel.ReferencingAttribute, recordId.Value, 50);
                    }
                }

                if (isRestrict && childCount > 0)
                {
                    // Blockers found!
                    var meta = GetEntityMetadata(rel.ReferencingEntity);
                    string nameAttr = meta?.PrimaryNameAttribute ?? "name";

                    foreach (var sample in sampleRecords)
                    {
                        string recName = GetRecordDisplayName(sample, nameAttr);
                        result.RestrictBlockers.Add(new BlockingRecordItem
                        {
                            ParentEntity = entityLogicalName,
                            ParentRecordId = recordId ?? Guid.Empty,
                            ChildEntity = rel.ReferencingEntity,
                            ChildEntityDisplayName = rel.ReferencingEntityDisplayName,
                            ChildRecordId = sample.Id,
                            ChildRecordName = recName,
                            LookupAttributeName = rel.ReferencingAttribute,
                            RelationshipSchemaName = rel.SchemaName
                        });
                    }
                }

                if (willCascade)
                {
                    directChildren += childCount;
                    totalBlastRadius += childCount;

                    var childNode = new CascadeTreeNode
                    {
                        EntityLogicalName = rel.ReferencingEntity,
                        EntityDisplayName = rel.ReferencingEntityDisplayName,
                        RelationshipSchemaName = rel.SchemaName,
                        LookupAttributeName = rel.ReferencingAttribute,
                        Level = 1,
                        CascadeBehavior = rule ?? CascadeType.NoCascade,
                        DirectRecordCount = childCount,
                        TotalSubtreeRecordCount = childCount
                    };

                    // Populate affected records for level 1
                    if (sampleRecords.Count > 0)
                    {
                        var meta = GetEntityMetadata(rel.ReferencingEntity);
                        string nameAttr = meta?.PrimaryNameAttribute ?? "name";

                        foreach (var sample in sampleRecords)
                        {
                            string recName = GetRecordDisplayName(sample, nameAttr);
                            var item = new AffectedRecordItem
                            {
                                Level = 1,
                                EntityLogicalName = rel.ReferencingEntity,
                                EntityDisplayName = rel.ReferencingEntityDisplayName,
                                RecordId = sample.Id,
                                RecordName = recName,
                                LookupAttributeName = rel.ReferencingAttribute,
                                RelationshipSchemaName = rel.SchemaName,
                                CascadeBehavior = (rule ?? CascadeType.Cascade).ToString(),
                                ActionImpact = $"Will be affected ({operation})"
                            };
                            childNode.SampleRecords.Add(item);
                            result.AffectedRecords.Add(item);
                        }
                    }

                    rootNode.Children.Add(childNode);

                    // Deeper recursion if maxDepth > 1 and there are child records
                    if (maxDepth > 1 && (!recordId.HasValue || childCount > 0))
                    {
                        int subRadius = TraverseDescendants(childNode, operation, 2, maxDepth, sampleRecords, visited, result);
                        deepDescendants += subRadius;
                        totalBlastRadius += subRadius;
                        childNode.TotalSubtreeRecordCount += subRadius;
                    }

                    // Add to breakdown rows
                    result.BreakdownRows.Add(new RelationshipBreakdownRow
                    {
                        ChildEntity = rel.ReferencingEntity,
                        ChildDisplayName = rel.ReferencingEntityDisplayName,
                        RelationshipSchema = rel.SchemaName,
                        LookupAttribute = rel.ReferencingAttribute,
                        Level = 1,
                        CascadeBehavior = rule?.ToString() ?? "Cascade",
                        AffectedCount = childCount,
                        RiskBadge = childCount > 500 ? "🔴 High" : (childCount > 50 ? "🟡 Moderate" : "🟢 Low"),
                        ActionTypeImpact = $"Cascades {operation}"
                    });
                }
                else if (isRestrict && childCount > 0)
                {
                    var blockerNode = new CascadeTreeNode
                    {
                        EntityLogicalName = rel.ReferencingEntity,
                        EntityDisplayName = rel.ReferencingEntityDisplayName,
                        RelationshipSchemaName = rel.SchemaName,
                        LookupAttributeName = rel.ReferencingAttribute,
                        Level = 1,
                        CascadeBehavior = CascadeType.Restrict,
                        DirectRecordCount = childCount,
                        TotalSubtreeRecordCount = childCount,
                        IsRestrictBlocker = true
                    };
                    rootNode.Children.Add(blockerNode);

                    result.BreakdownRows.Add(new RelationshipBreakdownRow
                    {
                        ChildEntity = rel.ReferencingEntity,
                        ChildDisplayName = rel.ReferencingEntityDisplayName,
                        RelationshipSchema = rel.SchemaName,
                        LookupAttribute = rel.ReferencingAttribute,
                        Level = 1,
                        CascadeBehavior = "Restrict (BLOCKER)",
                        AffectedCount = childCount,
                        RiskBadge = "🛑 BLOCKS DELETE",
                        ActionTypeImpact = "Operation will FAIL with RestrictDelete error"
                    });
                }
            }

            rootNode.TotalSubtreeRecordCount = totalBlastRadius;
            result.TotalBlastRadiusRecords = totalBlastRadius;
            result.DirectChildrenCount = directChildren;
            result.DeepDescendantsCount = deepDescendants;

            progressCallback?.Invoke("Evaluating timeout risks and POA table impact...", 85);

            // Evaluate Timeout Risk
            if (result.TotalBlastRadiusRecords >= 5000)
            {
                result.TimeoutRisk = CascadeRiskLevel.CriticalTimeout;
                result.EstimatedExecutionTimeSeconds = (int)(result.TotalBlastRadiusRecords * 0.05); // ~250+ seconds
            }
            else if (result.TotalBlastRadiusRecords >= 2000)
            {
                result.TimeoutRisk = CascadeRiskLevel.High;
                result.EstimatedExecutionTimeSeconds = (int)(result.TotalBlastRadiusRecords * 0.035);
            }
            else if (result.TotalBlastRadiusRecords >= 500)
            {
                result.TimeoutRisk = CascadeRiskLevel.Moderate;
                result.EstimatedExecutionTimeSeconds = (int)(result.TotalBlastRadiusRecords * 0.02);
            }
            else
            {
                result.TimeoutRisk = CascadeRiskLevel.Safe;
                result.EstimatedExecutionTimeSeconds = Math.Max(1, (int)(result.TotalBlastRadiusRecords * 0.01));
            }

            // Calculate POA Impact (Share / Unshare)
            if (operation == CascadeOperation.Share || operation == CascadeOperation.Unshare)
            {
                int estimatedPoaRows = result.TotalBlastRadiusRecords;
                result.PoaImpact = new PoaImpactInfo
                {
                    DirectPrincipalsCount = 1,
                    EstimatedDirectShares = 1,
                    EstimatedCascadeShares = result.TotalBlastRadiusRecords,
                    TotalEstimatedPoaRows = estimatedPoaRows,
                    RiskLevel = estimatedPoaRows > 5000 ? CascadeRiskLevel.CriticalTimeout : (estimatedPoaRows > 1000 ? CascadeRiskLevel.High : CascadeRiskLevel.Safe),
                    SummaryNotes = $"Each record shared cascades access, injecting an estimated {estimatedPoaRows:N0} rows into the PrincipalObjectAccess table."
                };
            }

            // Recommendations Generator
            GenerateRecommendations(result);

            progressCallback?.Invoke("Analysis Complete!", 100);
            return result;
        }

        private int TraverseDescendants(
            CascadeTreeNode parentNode,
            CascadeOperation operation,
            int currentDepth,
            int maxDepth,
            List<Entity> parentSampleRecords,
            HashSet<string> visited,
            CascadeSimulationResult result)
        {
            if (currentDepth > maxDepth) return 0;
            if (visited.Contains(parentNode.EntityLogicalName)) return 0;

            visited.Add(parentNode.EntityLogicalName);
            int subtotal = 0;

            var childRels = RetrieveOneToManyRelationships(parentNode.EntityLogicalName);
            foreach (var rel in childRels)
            {
                if (!rel.WillCascadeForOperation(operation)) continue;

                int childCount = 0;
                List<Entity> nextSampleRecords = new List<Entity>();

                if (parentSampleRecords != null && parentSampleRecords.Count > 0)
                {
                    // Query counts for sample parent records
                    foreach (var parentRec in parentSampleRecords.Take(5))
                    {
                        int cnt = QueryRecordCount(rel.ReferencingEntity, rel.ReferencingAttribute, parentRec.Id);
                        childCount += cnt;
                        if (cnt > 0 && nextSampleRecords.Count < 50)
                        {
                            nextSampleRecords.AddRange(RetrieveChildRecordsSample(rel.ReferencingEntity, rel.ReferencingAttribute, parentRec.Id, 50));
                        }
                    }

                    // Extrapolate if sample was a subset
                    if (parentNode.DirectRecordCount > 5 && parentSampleRecords.Count > 0)
                    {
                        double ratio = (double)parentNode.DirectRecordCount / Math.Min(5, parentSampleRecords.Count);
                        childCount = (int)(childCount * ratio);
                    }
                }

                subtotal += childCount;

                var subNode = new CascadeTreeNode
                {
                    EntityLogicalName = rel.ReferencingEntity,
                    EntityDisplayName = rel.ReferencingEntityDisplayName,
                    RelationshipSchemaName = rel.SchemaName,
                    LookupAttributeName = rel.ReferencingAttribute,
                    Level = currentDepth,
                    CascadeBehavior = rel.GetRuleForOperation(operation) ?? CascadeType.NoCascade,
                    DirectRecordCount = childCount,
                    TotalSubtreeRecordCount = childCount
                };

                // Populate affected records for descendants
                if (nextSampleRecords.Count > 0)
                {
                    var meta = GetEntityMetadata(rel.ReferencingEntity);
                    string nameAttr = meta?.PrimaryNameAttribute ?? "name";

                    foreach (var sample in nextSampleRecords)
                    {
                        string recName = GetRecordDisplayName(sample, nameAttr);
                        var item = new AffectedRecordItem
                        {
                            Level = currentDepth,
                            EntityLogicalName = rel.ReferencingEntity,
                            EntityDisplayName = rel.ReferencingEntityDisplayName,
                            RecordId = sample.Id,
                            RecordName = recName,
                            LookupAttributeName = rel.ReferencingAttribute,
                            RelationshipSchemaName = rel.SchemaName,
                            CascadeBehavior = (rel.GetRuleForOperation(operation) ?? CascadeType.NoCascade).ToString(),
                            ActionImpact = $"Will be affected ({operation})"
                        };
                        subNode.SampleRecords.Add(item);
                        result.AffectedRecords.Add(item);
                    }
                }

                parentNode.Children.Add(subNode);

                if (currentDepth < maxDepth)
                {
                    int deeperCount = TraverseDescendants(subNode, operation, currentDepth + 1, maxDepth, nextSampleRecords, visited, result);
                    subtotal += deeperCount;
                    subNode.TotalSubtreeRecordCount += deeperCount;
                }
            }

            visited.Remove(parentNode.EntityLogicalName);
            return subtotal;
        }

        private void GenerateRecommendations(CascadeSimulationResult result)
        {
            if (result.RestrictBlockers.Count > 0)
            {
                result.Recommendations.Add($"🛑 Restrict Delete Blocker: Found {result.RestrictBlockers.Count} blocking relationship(s) configured with 'RestrictDelete'. You must manually delete or reassign child records before deleting this record.");
            }

            if (result.TotalBlastRadiusRecords >= 5000)
            {
                result.Recommendations.Add($"⏱️ SQL Timeout Hazard: The estimated blast radius of {result.TotalBlastRadiusRecords:N0} records exceeds the safe threshold for synchronous Dataverse operations. Direct execution will likely abort with error 0x80040265. Recommend running via an asynchronous background job or chunked batches.");
            }

            if (result.Operation == CascadeOperation.Share && result.PoaImpact.TotalEstimatedPoaRows > 1000)
            {
                result.Recommendations.Add($"💣 POA Table Bloat: Sharing this record will inject ~{result.PoaImpact.TotalEstimatedPoaRows:N0} rows into the PrincipalObjectAccess table. Consider granting access via Security Roles or Access Teams rather than cascading shares.");
            }

            if (result.Operation == CascadeOperation.Delete && result.DeepDescendantsCount > 500)
            {
                result.Recommendations.Add($"⚠️ Deep Cascade Delete: Over {result.DeepDescendantsCount:N0} grandchild records will be deleted across multiple levels. Review relationships with 'Cascade All' to verify if 'RemoveLink' is more appropriate.");
            }

            if (result.Recommendations.Count == 0)
            {
                result.Recommendations.Add("✅ Safe Operation: Blast radius is low with no Restrict blockers or critical performance hazards detected.");
            }
        }
    }
}
