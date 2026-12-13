# Notas de migración

## Decisiones

- Se migró MVC 5 a ASP.NET Core MVC en .NET 8. El modelo de controladores y vistas conserva el flujo original y permite comparar directamente los endpoints existentes.
- Se registraron los servicios en el contenedor de dependencias y se eliminó la creación directa de servicios desde controladores.
- El borrador de orden se serializa en la sesión ASP.NET Core. Al confirmar, se escribe un registro JSON Lines completo por orden en `App_Data/compliance_audit.jsonl`; la vista Auditoría lo vuelve consultable.
- Los depósitos validan monto, extensión y límite de 5 MB. El comprobante se guarda con nombre generado y los metadatos en `App_Data/deposits.json`; la vista los lista como Pendiente de validación.
- `RequestTimingMiddleware` registra método, ruta, estado, duración y TraceId usando el sistema de logging de ASP.NET Core.

## Prácticas corregidas

- En el origen, el servicio de depósitos no comprobaba el límite ni las extensiones y guardaba el nombre suministrado por el cliente. La versión migrada limita tipos/tamaño y genera el nombre del archivo.
- El origen guardaba líneas de órdenes confirmadas solo en memoria y auditaba cada línea por separado, lo que perdía información al reiniciar y no agrupaba las órdenes. Ahora cada confirmación queda agrupada y persistida.
- Se agregó validación de cantidades e instrumentos en el servidor, además de protección antifalsificación en los formularios POST.

## Ejecución

Desde esta carpeta: `dotnet run --project src/PortfolioOrderApp/PortfolioOrderApp.csproj`.

El catálogo y el borrador permanecen en memoria/sesión. Auditoría y solicitudes de depósito se almacenan bajo `src/PortfolioOrderApp/App_Data`; los comprobantes quedan en `src/PortfolioOrderApp/Content/uploads/deposits`.
