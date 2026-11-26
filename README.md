# Cascade Impact Analyzer

XrmToolBox tool for calculating cascade relationship blast radius in Microsoft Dataverse.

## Key Features
- **Blast Radius Simulator**: Evaluates impact of Delete, Assign, Share, Unshare, Reparent, and Merge operations across 1:N Dataverse relationships.
- **Restrict Delete Blocker Finder**: Identifies blocking child records that prevent parent deletion under Restrict rules.
- **Hierarchy Tree**: Displays multi-level cascade dependencies up to 5 levels deep with color-coded risk levels.
- **SQL Timeout Risk Estimator**: Assesses synchronous execution risks based on affected record volume.
- **POA Explosion Calculator**: Projects row inflation in the PrincipalObjectAccess table for share activities.
- **Audit Export**: Generates HTML and CSV audit reports.

## UI Standards
- Searchable dropdowns with autocomplete for tables, records, and parameters.
- Read-only simulation using aggregate count queries.

## Author & Sponsor
- Developed by Apoorv Gupta
- Support development: https://github.com/sponsors/apoorvgupta1709
- License: MIT
