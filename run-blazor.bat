@echo off
echo === Iniciando HEI Blazor UI ===
echo URL: https://localhost:5002
echo Login: admin@hei.local / Admin123!
echo.
dotnet run --project src/Hei.Blazor/Hei.Blazor.csproj --launch-profile Hei.Blazor
