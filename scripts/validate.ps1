#Requires -Version 5
Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
Set-Location (Split-Path $PSScriptRoot -Parent)
& "$PSScriptRoot\test.ps1"
dotnet build src/CSharpTesting.Domain/CSharpTesting.Domain.csproj -c Release
