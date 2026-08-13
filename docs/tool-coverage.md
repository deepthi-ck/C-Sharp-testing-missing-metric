# Tool coverage

Primary tool names are taken from the **C# Primary** column of `Testable_Strategy_Metrics_Mapping_v0.2.xlsx`. Versions come from the language matrix. Tool names are not invented.

| Primary tool (Excel) | Matrix versions | How this repo exercises it | Command / config |
|---|---|---|---|
| lizard | net8.0, net9.0 | `TaskScoringService` linear scoring | Testable lizard on `src/` |
| Roslyn | net6–net10 | Cognitive complexity / lint | `dotnet build` |
| jscpd | net8.0, net9.0 | Controllers/services without cloned document builders | `npx jscpd src` |
| roslyn sast | net6–net10 | Sanitizer, hashed passwords, RBAC | `dotnet build` analyzers |
| Semgrep | net8.0, net9.0 | Same SAST surface | Testable Semgrep |
| `dotnet list package --include-transitive --vulnerable --format json (NuGet audit)` | net8.0, net9.0 | Minimal csproj graph | `dotnet list package --vulnerable --include-transitive` |
| Coverlet | net472, net48, net8, net9 | xUnit suite | `dotnet test` + coverlet.collector |
| OpenTelemetry (.NET) + OTLP/Jaeger/Zipkin exporter | net8.0, net9.0 | `TraceProbe` ActivitySource (built-in `System.Diagnostics`) | no extra exporter package |
| altcover | net10, net45, net472, net6, net8 | Coverage alternative to Coverlet | optional `altcover` |
| Stryker.NET | net45, net48, net6, net8 | Scoring assertions | `dotnet stryker` (optional) |
| pydriller | process | `scripts/git_churn.py` | `python scripts/git_churn.py` |

## Confidence Engine tools (not White Box L5 replacements)

| Tool | Category | Evidence |
|---|---|---|
| Lizard | Algorithmic Complexity | CC ≤ 15, nest &lt; 3 |
| Semgrep-style query rules | Database Query Analysis | `ListByProjectIdsAsync` then in-memory loop |
| Checkov / tfsec / kics | IaC | `infrastructure/terraform/main.tf` |
| Gitleaks | Secrets | empty `.env.example` |
