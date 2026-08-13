FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY src/CSharpTesting.Api/bin/Release/net8.0/publish/ ./
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "CSharpTesting.Api.dll"]
