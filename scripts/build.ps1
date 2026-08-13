#Requires -Version 5
Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
Set-Location (Split-Path $PSScriptRoot -Parent)
dotnet build src/CSharpTesting.Api/CSharpTesting.Api.csproj -c Release
