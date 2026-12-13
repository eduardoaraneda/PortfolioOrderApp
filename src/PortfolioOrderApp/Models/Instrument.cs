namespace PortfolioOrderApp.Models;

public sealed class Instrument
{
    public int Id { get; init; }
    public string Ticker { get; init; } = "";
    public string Name { get; init; } = "";
    public string AssetType { get; init; } = "";
    public decimal Price { get; init; }
}
