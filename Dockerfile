# Multi-stage production build for .NET 8 Web API
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files and restore dependencies
COPY ["FintechLedger.sln", "./"]
COPY ["src/FintechLedger.Domain/FintechLedger.Domain.csproj", "src/FintechLedger.Domain/"]
COPY ["src/FintechLedger.Application/FintechLedger.Application.csproj", "src/FintechLedger.Application/"]
COPY ["src/FintechLedger.Infrastructure/FintechLedger.Infrastructure.csproj", "src/FintechLedger.Infrastructure/"]
COPY ["src/FintechLedger.Api/FintechLedger.Api.csproj", "src/FintechLedger.Api/"]
COPY ["tests/FintechLedger.UnitTests/FintechLedger.UnitTests.csproj", "tests/FintechLedger.UnitTests/"]

RUN dotnet restore "FintechLedger.sln"

# Copy full source and build
COPY . .
RUN dotnet build "FintechLedger.sln" -c Release -o /app/build

# Stage 2: Test Runner in Container
FROM build AS testrunner
RUN dotnet test "tests/FintechLedger.UnitTests/FintechLedger.UnitTests.csproj" -c Release --no-restore

# Stage 3: Publish
FROM build AS publish
RUN dotnet publish "src/FintechLedger.Api/FintechLedger.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: Minimal Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Security: non-root user
USER app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "FintechLedger.Api.dll"]
