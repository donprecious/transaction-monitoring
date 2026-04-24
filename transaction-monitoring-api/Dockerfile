# syntax=docker/dockerfile:1.7
#
# Multi-stage image for the transaction-monitoring Web API (.NET 10).
# Build context is expected to be the repository root (where this file lives)
# so that Directory.Build.props, Directory.Packages.props and global.json —
# all required by `dotnet restore` — are visible to the build stage.
#
#   docker build -t transaction-monitoring-api .
#   docker run --rm -p 8080:8080 \
#       -e ConnectionStrings__transaction_monitoring_apiDb="Host=host.docker.internal;Port=5432;Database=transaction_monitoring_apiDb;Username=admin;Password=password;" \
#       transaction-monitoring-api

ARG DOTNET_VERSION=10.0

# ---------- build ----------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the files `dotnet restore` needs *first* so that the restore layer can be
# cached across source-only changes. Every project that participates in the
# Web project's dependency graph is listed here.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/Shared/Shared.csproj                   src/Shared/
COPY src/Domain/Domain.csproj                   src/Domain/
COPY src/Application/Application.csproj         src/Application/
COPY src/Infrastructure/Infrastructure.csproj   src/Infrastructure/
COPY src/ServiceDefaults/ServiceDefaults.csproj src/ServiceDefaults/
COPY src/Web/Web.csproj                         src/Web/

RUN dotnet restore src/Web/Web.csproj

# Now pull in the rest of the source and publish a framework-dependent build.
# Self-contained publishing is avoided so we benefit from the slim runtime image.
COPY src/ src/
RUN dotnet publish src/Web/Web.csproj \
    --configuration ${BUILD_CONFIGURATION} \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# ---------- runtime --------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime

# Run as the pre-baked non-root user shipped in the aspnet image.
USER $APP_UID
WORKDIR /app

# Kestrel listens on 8080 by default in .NET 8+ container images; make it
# explicit so the contract is visible to orchestrators.
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true
EXPOSE 8080

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "transaction_monitoring_api.Web.dll"]
