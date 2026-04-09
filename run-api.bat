@echo off
echo === Iniciando HEI API ===
echo Base de datos: (localdb)\MSSQLLocalDB
echo Swagger: https://localhost:5001/swagger
echo.
dotnet run --project src/Hei.Api/Hei.Api.csproj --launch-profile Hei.Api
