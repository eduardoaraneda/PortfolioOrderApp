using System.Text.Json;
using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Services;

public sealed class DepositRequestService(IWebHostEnvironment environment)
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".pdf" };
    private readonly object _gate = new();
    private string DataDirectory => Path.Combine(environment.ContentRootPath, "App_Data");
    private string MetadataPath => Path.Combine(DataDirectory, "deposits.json");

    public IReadOnlyList<DepositRequest> GetAll()
    {
        lock (_gate)
        {
            if (!File.Exists(MetadataPath)) return [];
            return (JsonSerializer.Deserialize<List<DepositRequest>>(File.ReadAllText(MetadataPath)) ?? [])
                .OrderByDescending(item => item.RequestedAtUtc).ToArray();
        }
    }

    public async Task<(bool Success, string Error)> TryCreateDepositAsync(decimal amount, IFormFile? receiptFile, CancellationToken cancellationToken)
    {
        if (amount <= 0) return (false, "El monto debe ser mayor a cero.");
        if (receiptFile is null || receiptFile.Length == 0) return (false, "Debes adjuntar el comprobante de la transferencia.");
        if (receiptFile.Length > MaxFileSize) return (false, "El comprobante no puede superar 5 MB.");
        var extension = Path.GetExtension(Path.GetFileName(receiptFile.FileName));
        if (!AllowedExtensions.Contains(extension)) return (false, "Solo se permiten archivos JPEG, PNG o PDF.");

        Directory.CreateDirectory(DataDirectory);
        var uploads = Path.Combine(environment.ContentRootPath, "Content", "uploads", "deposits");
        Directory.CreateDirectory(uploads);
        lock (_gate)
        {
            var deposits = File.Exists(MetadataPath)
                ? JsonSerializer.Deserialize<List<DepositRequest>>(File.ReadAllText(MetadataPath)) ?? [] : [];
            var id = deposits.Count == 0 ? 1 : deposits.Max(item => item.Id) + 1;
            var safeName = $"deposit-{id}{extension.ToLowerInvariant()}";
            using var stream = new FileStream(Path.Combine(uploads, safeName), FileMode.CreateNew, FileAccess.Write, FileShare.None);
            receiptFile.CopyTo(stream);
            deposits.Add(new DepositRequest { Id = id, Amount = amount, ReceiptFileName = safeName, RequestedAtUtc = DateTime.UtcNow });
            File.WriteAllText(MetadataPath, JsonSerializer.Serialize(deposits, new JsonSerializerOptions { WriteIndented = true }));
        }
        await Task.CompletedTask;
        return (true, "");
    }
}
