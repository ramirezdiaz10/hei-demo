# ─── Stage 1: build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto para restaurar dependencias en capa cacheada
COPY ["src/Hei.Shared/Hei.Shared.csproj",          "src/Hei.Shared/"]
COPY ["src/Hei.Domain/Hei.Domain.csproj",           "src/Hei.Domain/"]
COPY ["src/Hei.Application/Hei.Application.csproj", "src/Hei.Application/"]
COPY ["src/Hei.Infrastructure/Hei.Infrastructure.csproj", "src/Hei.Infrastructure/"]
COPY ["src/Hei.Blazor/Hei.Blazor.csproj",           "src/Hei.Blazor/"]
COPY ["HEI.sln", "./"]

RUN dotnet restore "src/Hei.Blazor/Hei.Blazor.csproj"

# Copiar el resto del código fuente
COPY src/ src/

# Publicar Hei.Blazor en Release
RUN dotnet publish "src/Hei.Blazor/Hei.Blazor.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ─── Stage 2: runtime ─────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Crear directorio de uploads efímero
RUN mkdir -p /tmp/uploads

COPY --from=build /app/publish .

# Puerto por defecto 8080; Render sobreescribe PORT en runtime
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080

EXPOSE 8080

# Shell form para que $PORT se expanda en runtime (no en build time)
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT} dotnet Hei.Blazor.dll"]
