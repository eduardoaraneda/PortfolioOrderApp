namespace PortfolioOrderApp.Models;

public enum OrderSide { Compra, Venta }

public sealed class OrderLine
{
    public int InstrumentId { get; set; }
    public OrderSide Side { get; set; }
    public int Quantity { get; set; }
}

public sealed class OrderConfirmation
{
    public Guid OrderId { get; set; }
    public DateTime ConfirmedAtUtc { get; set; }
    public List<ConfirmedOrderLine> Lines { get; set; } = [];
}

public sealed class ConfirmedOrderLine
{
    public string Ticker { get; set; } = "";
    public OrderSide Side { get; set; }
    public int Quantity { get; set; }
}
