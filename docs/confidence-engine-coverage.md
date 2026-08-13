# Confidence Engine coverage

The screenshot is a **UI/category reference only**. Numeric scores are not copied. This repository is designed so Testable can display the categories below after a genuine run. PASS/FAIL is decided only at https://staging-frontend.testable.cloud/confidence-engine.

## Performance → Static Analysis

| Category | Subcategory | Tool | C# source | Class / method | Test |
|---|---|---|---|---|---|
| Performance | Algorithmic Complexity | lizard / Roslyn | `TaskScoringService.cs` | `BacklogRisk`, `SlaBand` | UnitTests |
| Performance | Database Query Analysis | Semgrep-style ORM rules | `Repositories.cs`, `TaskQueryAggregator.cs` | `ListByProjectIdsAsync` | IntegrationTests |
| Performance | Memory Management | alloc rules | `BoundedProcessor.cs`, `ReportCache.cs` | `StreamRows`, LRU cache | PerformanceTests |
| Performance | Concurrency Analysis | lock/shared-state | `WorkQueue.cs` | `Submit`, `Drain` | UnitTests |

## Dependency Analysis

| Subcategory | Evidence |
|---|---|
| Bundle Size Analysis | Only EF InMemory + test SDK packages; no unused usings |
| Build Performance | `.github/workflows/ci.yml`, `dotnet test` |
| Dependency Graph Analysis | Api → Application → Domain; Infrastructure → Application; no cycles |

## Security

| Subcategory | Evidence |
|---|---|
| CIS Benchmark | Terraform KMS rotation, VPC flow logs, backups, IAM DB auth |
| Open Firewall Rules | `0.0.0.0/0` only on TCP 443 |
| Public Storage Access | S3 `block_public_* = true` |
| Unencrypted Storage | S3 SSE-KMS, RDS/EBS encrypted |
| Access Control | Basic auth, roles, `[Authorize(Policy = "AdminOnly")]` |
| Change Management Testing | CODEOWNERS, PR template, Dependabot, Actions |
| Secret & Credential Scanning | No live secrets; demo password env only |
