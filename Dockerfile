# syntax=docker/dockerfile:1.7

# Estágio 1: restore + publish (camadas otimizadas para cache)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["LifeOs-API.csproj", "./"]
RUN dotnet restore "LifeOs-API.csproj"

COPY . .
RUN dotnet publish "LifeOs-API.csproj" -c Release -o /app/publish --no-restore

# Estágio 2: runtime ASP.NET Core enxuto
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

# curl para o healthcheck /health declarado no compose
RUN apt-get update \
 && apt-get install -y --no-install-recommends curl \
 && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# 'app' já existe na imagem aspnet (UID 1654)
RUN chown -R app:app /app
USER app

EXPOSE 8080

ENTRYPOINT ["dotnet", "LifeOs-API.dll"]
