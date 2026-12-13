using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Services;

public sealed class InstrumentCatalogService
{
    private static readonly IReadOnlyList<Instrument> Instruments =
    [
        new() { Id = 1, Ticker = "AAPL", Name = "Apple Inc.", AssetType = "Acción", Price = 195.30m },
        new() { Id = 2, Ticker = "TLT", Name = "iShares 20+ Year Treasury Bond ETF", AssetType = "ETF", Price = 92.15m },
        new() { Id = 3, Ticker = "VWO", Name = "Vanguard FTSE Emerging Markets ETF", AssetType = "ETF", Price = 44.80m },
        new() { Id = 4, Ticker = "BONO10Y", Name = "Bono soberano 10 años", AssetType = "Bono", Price = 101.20m }
    ];

    public IReadOnlyList<Instrument> GetInstruments() => Instruments;
    public Instrument? GetById(int id) => Instruments.FirstOrDefault(item => item.Id == id);
}
