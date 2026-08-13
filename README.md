# CSharpTesting (`C-Sharp-testing-missing-metric`)

Task / project management platform (ASP.NET Core 8, EF Core InMemory, xUnit) built to validate Testable’s **C#** language support, the white-box metrics (103 minus Abstraction Potential, Regression Focus Mapping, Synchronization Verification, Violation Density per KLOC, and Resource Waste Identification) in `Testable_Strategy_Metrics_Mapping_v0.2.xlsx`, the eight C#/.NET rows in `Testable_Language_Version_Matrix_Verbatim_Fixed.xlsx`, and Confidence Engine categories after a genuine Testable run.

GitHub (closest valid name; `#` is not allowed in GitHub repository names): [https://github.com/deepthi-ck/C-Sharp-testing-missing-metric](https://github.com/deepthi-ck/C-Sharp-testing-missing-metric)

Requested identity: `c#-testing` / encoded URL `c%23-testing`. Project name: **CSharpTesting**.

Confidence Scores are **not** hard-coded. PASS/FAIL is decided only by Testable after you connect this repository.

## Architecture

```
C-Sharp-testing-missing-metric/
├── CSharpTesting.slnx
├── src/CSharpTesting.Api            net8.0 ASP.NET Core
├── src/CSharpTesting.Application    net6.0;net7.0;net8.0;net9.0;net10.0
├── src/CSharpTesting.Domain         net6.0;net7.0;net8.0;net9.0;net10.0
├── src/CSharpTesting.Infrastructure net8.0 EF Core
├── src/CSharpTesting.Performance    net8.0 algorithms/memory/concurrency
├── src/CSharpTesting.Legacy/Net45   net45  (C#_net42.0 → matrix net45)
├── src/CSharpTesting.Legacy/Net48   net48  (C#_net648.0 → matrix net48)
├── src/CSharpTesting.Legacy/Net472  net472 (C#_net472.0)
├── tests/                           unit, integration, security, performance, functional
└── infrastructure/terraform         CIS-oriented AWS IaC
```

Dependency graph: **Api → Application → Domain**; **Infrastructure → Application**; **Performance → Application**. No cycles.

## C# / .NET versions

See [docs/version-compatibility.md](docs/version-compatibility.md). Matrix-verified TFMs: **net6.0, net7.0, net8.0, net9.0, net10.0, net45, net48, net472**.

Requires a .NET 8+ SDK (`global.json` rolls forward to 10).

## Build / test / run

```powershell
dotnet test tests/CSharpTesting.UnitTests
.\scripts\test.ps1
dotnet run --project src/CSharpTesting.Api
```

- Health: http://127.0.0.1:8080/health
- Demo password is **not** committed. Set `CSHARP_TESTING_DEMO_PASSWORD` only in local env if you seed users.

## Coverage docs

- 98 metrics: [docs/metric-coverage.md](docs/metric-coverage.md)
- Tools: [docs/tool-coverage.md](docs/tool-coverage.md)
- Performance / dependency / security gates: [docs/confidence-engine-coverage.md](docs/confidence-engine-coverage.md)
- IaC / SOC 2 / secrets: [docs/security-coverage.md](docs/security-coverage.md)
- Testable workflow: [docs/testable-execution.md](docs/testable-execution.md)

## Known limitations

- Legacy Framework projects need Windows targeting packs; CI tests the modern net8 API.
- `C#_net42.0` and `C#_net648.0` are not Microsoft TFMs and are not in the Excel matrix; they are represented by **net45** and **net48**.
- Final Confidence Engine PASS/FAIL requires connecting this GitHub repo in Testable staging. This README does not claim scores have passed.
