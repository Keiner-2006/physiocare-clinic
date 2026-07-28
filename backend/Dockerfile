# ETAPA 1: CONSTRUIR
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar archivo de solucion
COPY FisioTrackWeb.sln ./

# Copiar todos los .csproj preservando estructura
COPY FisioTrackWeb.Api/*.csproj FisioTrackWeb.Api/
COPY FisioTrackWeb.Application/*.csproj FisioTrackWeb.Application/
COPY FisioTrackWeb.Domain/*.csproj FisioTrackWeb.Domain/
COPY FisioTrackWeb.Infrastructure/*.csproj FisioTrackWeb.Infrastructure/
COPY FisioTrackWeb/*.csproj FisioTrackWeb/
COPY FisioTrackWeb.Test/*.csproj FisioTrackWeb.Test/

# Restaurar dependencias
RUN dotnet restore

# Copiar todo y compilar
COPY . .
RUN dotnet publish FisioTrackWeb.Api/FisioTrackWeb.Api.csproj -c Release -o /app/publish

# ETAPA 2: EJECUTAR
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "FisioTrackWeb.Api.dll"]
