FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Erst nur die Projektdateien kopieren, damit der Restore im Cache bleibt
COPY LanPlanner.slnx ./
COPY src/LanPlanner.Api/LanPlanner.Api.csproj src/LanPlanner.Api/
COPY src/LanPlanner.Application/LanPlanner.Application.csproj src/LanPlanner.Application/
COPY src/LanPlanner.Domain/LanPlanner.Domain.csproj src/LanPlanner.Domain/
COPY src/LanPlanner.Infrastructure/LanPlanner.Infrastructure.csproj src/LanPlanner.Infrastructure/
RUN dotnet restore src/LanPlanner.Api/LanPlanner.Api.csproj

COPY src/ src/
RUN dotnet publish src/LanPlanner.Api/LanPlanner.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "LanPlanner.Api.dll"]

# ===================== NEU: Migrator =====================

# Stufe A: Bundle bauen
FROM build AS migrator-build
WORKDIR /src

# Scheinwerte, damit die API beim Bauen starten kann
ENV ConnectionStrings__LanPlanner="Host=localhost;Database=dummy"
ENV AccessJwt__Issuer="dummy"
ENV AccessJwt__Audience="dummy"
ENV AccessJwt__SigningKey="dummy-dummy-dummy-dummy-dummy-dummy"

# dotnet-ef in der Version aus Baustein 1 holen
COPY .config/ .config/
RUN dotnet tool restore

# NEU: Pakete für Linux 64 Bit holen (das Bundle wird für diese Plattform gebaut)
RUN dotnet restore src/LanPlanner.Api/LanPlanner.Api.csproj --runtime linux-x64

# Das Bundle bauen: eine Datei namens efbundle
RUN dotnet ef migrations bundle \
        --project src/LanPlanner.Infrastructure \
        --startup-project src/LanPlanner.Api \
        --configuration Release \
        --self-contained \
        --runtime linux-x64 \
        --output /migrator/efbundle

# Stufe B: kleines Image, in dem nur das Bundle liegt
FROM mcr.microsoft.com/dotnet/runtime-deps:10.0 AS migrator
WORKDIR /migrator
COPY --from=migrator-build /migrator/efbundle .

# Cloudflare-Scheinwerte auch hier, falls die API beim Migrieren nochmal kurz startet.
# Die echte Datenbankadresse kommt später von außen (Compose).
ENV AccessJwt__Issuer="dummy"
ENV AccessJwt__Audience="dummy"
ENV AccessJwt__SigningKey="dummy-dummy-dummy-dummy-dummy-dummy"
ENV DOTNET_BUNDLE_EXTRACT_BASE_DIR=/tmp

USER $APP_UID
ENTRYPOINT ["./efbundle"]

# =================== Ende NEU ===================


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "LanPlanner.Api.dll"]