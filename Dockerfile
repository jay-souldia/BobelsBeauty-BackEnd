# syntax=docker/dockerfile:1

# ============================================================
#  Étape 1 : build & publish
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copie des seuls .csproj d'abord : le layer `restore` reste en cache
# tant que les dépendances NuGet ne changent pas.
COPY nuget.config ./
COPY BobelsBeauty.Domain/BobelsBeauty.Domain.csproj                 BobelsBeauty.Domain/
COPY BobelsBeauty.Application/BobelsBeauty.Application.csproj       BobelsBeauty.Application/
COPY BobelsBeauty.Infrastructure/BobelsBeauty.Infrastructure.csproj BobelsBeauty.Infrastructure/
COPY BobelsBeauty.WebApi/BobelsBeauty.WebApi.csproj                 BobelsBeauty.WebApi/
RUN dotnet restore BobelsBeauty.WebApi/BobelsBeauty.WebApi.csproj

COPY . .
RUN dotnet publish BobelsBeauty.WebApi/BobelsBeauty.WebApi.csproj \
      --configuration Release \
      --no-restore \
      --output /app/publish \
      /p:UseAppHost=false

# ============================================================
#  Étape 2 : runtime
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# curl sert uniquement au HEALTHCHECK ci-dessous.
RUN apt-get update \
 && apt-get install --yes --no-install-recommends curl \
 && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish ./

# Les images .NET 8+ fournissent un utilisateur non-root `app` (UID dans $APP_UID).
# Le dossier d'uploads doit lui appartenir : c'est un point de montage en volume.
RUN mkdir -p /app/wwwroot/uploads && chown -R $APP_UID:$APP_UID /app/wwwroot
USER $APP_UID

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
  CMD curl --fail --silent http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "BobelsBeauty.WebApi.dll"]
