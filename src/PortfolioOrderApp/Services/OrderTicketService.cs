using System.Text.Json;
using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Services;

public sealed class OrderTicketService(IHttpContextAccessor accessor)
{
    private const string SessionKey = "CurrentOrderTicket";
    private ISession Session => accessor.HttpContext?.Session ?? throw new InvalidOperationException("No existe una sesión HTTP activa.");

    public List<OrderLine> GetDraft() => Session.GetString(SessionKey) is { } json
        ? JsonSerializer.Deserialize<List<OrderLine>>(json) ?? [] : [];

    public void AddLine(OrderLine line)
    {
        var draft = GetDraft();
        draft.Add(line);
        Session.SetString(SessionKey, JsonSerializer.Serialize(draft));
    }

    public bool RemoveLine(int index)
    {
        var draft = GetDraft();
        if (index < 0 || index >= draft.Count) return false;
        draft.RemoveAt(index);
        if (draft.Count == 0) Clear();
        else Session.SetString(SessionKey, JsonSerializer.Serialize(draft));
        return true;
    }

    public void Clear() => Session.Remove(SessionKey);

    public decimal GetEstimatedTotal(IEnumerable<Instrument> catalog) => GetDraft().Sum(line =>
        (catalog.FirstOrDefault(item => item.Id == line.InstrumentId)?.Price ?? 0) * line.Quantity);
}
