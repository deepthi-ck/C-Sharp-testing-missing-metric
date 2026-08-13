#Requires -Version 5
Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
Set-Location (Split-Path $PSScriptRoot -Parent)
dotnet test tests/CSharpTesting.UnitTests/CSharpTesting.UnitTests.csproj
dotnet test tests/CSharpTesting.IntegrationTests/CSharpTesting.IntegrationTests.csproj
dotnet test tests/CSharpTesting.SecurityTests/CSharpTesting.SecurityTests.csproj
dotnet test tests/CSharpTesting.PerformanceTests/CSharpTesting.PerformanceTests.csproj
dotnet test tests/CSharpTesting.FunctionalTests/CSharpTesting.FunctionalTests.csproj
