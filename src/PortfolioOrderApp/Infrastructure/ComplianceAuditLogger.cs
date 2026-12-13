using System.Text.Json;
using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Infrastructure;

public sealed class ComplianceAuditLogger(IWebHostEnvironment environment)
{
    private readonly object _gate = new();
    private string AuditPath => Path.Combine(environment.ContentRootPath, "App_Data", "compliance_audit.jsonl");

    public IReadOnlyList<OrderConfirmation> GetAll()
    {
        lock (_gate)
        {
            if (!File.Exists(AuditPath)) return [];
            return File.ReadLines(AuditPath).Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => JsonSerializer.Deserialize<OrderConfirmation>(line))
                .Where(item => item is not null).Cast<OrderConfirmation>()
                .OrderByDescending(item => item.ConfirmedAtUtc).ToArray();
        }
    }

    public void LogOrderConfirmation(IReadOnlyCollection<OrderLine> lines, IReadOnlyCollection<Instrument> catalog)
    {
        var record = new OrderConfirmation
        {
            OrderId = Guid.NewGuid(),
            ConfirmedAtUtc = DateTime.UtcNow,
            Lines = lines.Select(line => new ConfirmedOrderLine
            {
                Ticker = catalog.FirstOrDefault(item => item.Id == line.InstrumentId)?.Ticker ?? "N/A",
                Side = line.Side,
                Quantity = line.Quantity
            }).ToList()
        };
        Directory.CreateDirectory(Path.GetDirectoryName(AuditPath)!);
        lock (_gate) File.AppendAllText(AuditPath, JsonSerializer.Serialize(record) + Environment.NewLine);
    }
}
