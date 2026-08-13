# Testable execution

```text
GitHub Repository
        ↓
https://github.com/deepthi-ck/C-Sharp-testing-missing-metric
        ↓
Connect Repository in Testable
        ↓
Select C# / C-Sharp Repository
        ↓
Execute Pipeline
        ↓
C# Source Discovery (.sln / .csproj)
        ↓
Applicable Tools (lizard, Roslyn, jscpd, roslyn sast, Semgrep, NuGet audit, Coverlet, altcover, Stryker.NET, pydriller, Checkov, Gitleaks)
        ↓
98 Metric Analysis (5 metrics omitted)
        ↓
Performance / Dependency / Security / Compliance
        ↓
Evidence Generation
        ↓
Database Processing (Testable pipeline — not this repo)
        ↓
Confidence Engine
        ↓
https://staging-frontend.testable.cloud/confidence-engine
```

## Files expected to trigger tools

| File | Tools |
|---|---|
| `*.csproj` / `CSharpTesting.sln` | NuGet audit, bundle/build |
| `src/**/*.cs` | lizard, Roslyn, jscpd, Semgrep, Coverlet via tests |
| `tests/**/*.cs` | Coverlet, Stryker.NET |
| `infrastructure/terraform/main.tf` | Checkov / tfsec / kics |
| `.github/workflows/ci.yml` | Pipeline / change management |
| Git history | pydriller / git_churn |

This repository does not hard-code Confidence Scores or write to the Testable database.
