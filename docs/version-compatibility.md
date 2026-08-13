# Version compatibility

Source: `Testable_Language_Version_Matrix_Verbatim_Fixed.xlsx` → **Tool Matrix by Language** → C# **Supported Version** cells (verbatim).

The matrix lists exactly these eight C#/.NET identifiers:

`C# / .NET net6.0`, `net7.0`, `net8.0`, `net9.0`, `net10.0`, `net45`, `net48`, `net472`.

The task identifiers `C#_net42.0` and `C#_net648.0` do **not** appear in the matrix. They are mapped to the closest matrix TFMs (`net45` and `net48`). `C#_net472.0` matches `net472` verbatim.

| Testable Version | Matrix verbatim | Actual Target Framework | C# Language Version | Project | Features |
|---|---|---|---|---|---|
| C#_net6.0 | C# / .NET net6.0 | net6.0 | C# 10 | CSharpTesting.Domain, CSharpTesting.Application | records, nullable, pattern matching |
| C#_net7.0 | C# / .NET net7.0 | net7.0 | C# 11 | CSharpTesting.Domain, CSharpTesting.Application | same shared sources |
| C#_net8.0 | C# / .NET net8.0 | net8.0 | C# 12 | Api, Infrastructure, Performance, tests | ASP.NET Core, EF Core, async/await |
| C#_net9.0 | C# / .NET net9.0 | net9.0 | C# 13 | Domain / Application multi-target | same shared sources |
| C#_net10.0 | C# / .NET net10.0 | net10.0 | latest | Domain / Application multi-target | same shared sources; no net10-only syntax required |
| C#_net42.0 | **not listed**; matrix has `C# / .NET net45` | net45 | C# 5 | CSharpTesting.Legacy.Net45 | classic classes, no records/nullable |
| C#_net648.0 | **not listed**; matrix has `C# / .NET net48` | net48 | C# 7.3 | CSharpTesting.Legacy.Net48 | ternary, var; no records |
| C#_net472.0 | C# / .NET net472 | net472 | C# 7.3 | CSharpTesting.Legacy.Net472 | Framework 4.7.2 compatibility bridge |

## Runtime this repository targets

| Constraint | Value |
|---|---|
| Primary API | net8.0 (`CSharpTesting.Api`) |
| Shared libraries | `net6.0;net7.0;net8.0;net9.0;net10.0` |
| CI | .NET 8, 9, 10 |
| Framework TFMs | Isolated legacy projects so a missing targeting pack does not fail the modern build |

## Tool × versions (verbatim from the matrix)

| Tool | Matrix versions |
|---|---|
| lizard | net8.0, net9.0 |
| Roslyn | net6.0, net7.0, net8.0, net9.0, net10.0 |
| jscpd | net8.0, net9.0 |
| roslyn sast | net6.0–net10.0 |
| Semgrep | net8.0, net9.0 |
| NuGet audit (`dotnet list package --vulnerable`) | net8.0, net9.0 |
| Coverlet | net472, net48, net8.0, net9.0 |
| OpenTelemetry (.NET) | net8.0, net9.0 |
| altcover | net10.0, net45, net472, net6.0, net8.0 |
| Stryker.NET | net45, net48, net6.0, net8.0 |
