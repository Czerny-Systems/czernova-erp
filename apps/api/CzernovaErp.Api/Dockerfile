# Purpose: Multi-stage, non-root container for the Czernova ERP API.
# Product: Czernova ERP by Czerny Systems (https://www.czernysystems.com)
# Build context: apps/api (so the solution layout is preserved).
#   docker build -f CzernovaErp.Api/Dockerfile -t czernova-erp-api .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CzernovaErp.sln ./
COPY CzernovaErp.Api/CzernovaErp.Api.csproj CzernovaErp.Api/
RUN dotnet restore CzernovaErp.Api/CzernovaErp.Api.csproj
COPY CzernovaErp.Api/ CzernovaErp.Api/
RUN dotnet publish CzernovaErp.Api/CzernovaErp.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
# Non-root runtime user.
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && addgroup --system appgroup && adduser --system --ingroup appgroup appuser
COPY --from=build /app/publish ./
USER appuser
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:5080 \
    DOTNET_EnableDiagnostics=0
EXPOSE 5080
HEALTHCHECK --interval=30s --timeout=5s --retries=3 \
  CMD curl -f http://localhost:5080/health || exit 1
ENTRYPOINT ["dotnet", "CzernovaErp.Api.dll"]
