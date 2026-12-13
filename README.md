# PortfolioOrderApp migrado

La carpeta `PortfolioOrderApp/` conserva el proyecto original MVC 5 sobre .NET Framework 4.7 entregado para la prueba. La solución `PortfolioOrderApp.sln` abre la implementación migrada a ASP.NET Core 8, ubicada en `src/PortfolioOrderApp/`. La solución original se conservó como `PortfolioOrderApp-Legacy.sln`.

En Visual Studio Community 2026, abre `PortfolioOrderApp.sln`, espera a que cargue y presiona **F5** (o **Ctrl+F5**) para iniciar la aplicación. El perfil HTTPS abre `https://localhost:7209`; también está disponible `http://localhost:5170`.

Para ejecutarla por consola, usa .NET 8 y desde esta carpeta ejecuta:

```powershell
dotnet run --project src/PortfolioOrderApp/PortfolioOrderApp.csproj
```

Consulta [MIGRATION_NOTES.md](MIGRATION_NOTES.md) para las decisiones y diferencias de comportamiento.
