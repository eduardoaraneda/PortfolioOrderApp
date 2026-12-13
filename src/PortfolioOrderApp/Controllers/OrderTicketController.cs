using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Infrastructure;
using PortfolioOrderApp.Models;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Controllers;

public sealed class OrderTicketController(OrderTicketService ticket, InstrumentCatalogService catalog, ComplianceAuditLogger audit) : Controller
{
    public IActionResult Index()
    {
        ViewBag.EstimatedTotal = ticket.GetEstimatedTotal(catalog.GetInstruments());
        return View(ticket.GetDraft());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int instrumentId, OrderSide side, int quantity)
    {
        if (!ModelState.IsValid || catalog.GetById(instrumentId) is null || quantity <= 0 || quantity > 1_000_000 || !Enum.IsDefined(side))
            return BadRequest("Instrumento, operación o cantidad no válidos.");
        ticket.AddLine(new OrderLine { InstrumentId = instrumentId, Side = side, Quantity = quantity });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int index)
    {
        if (!ticket.RemoveLine(index)) return BadRequest("La línea indicada ya no existe en la orden.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Confirm()
    {
        var draft = ticket.GetDraft();
        if (draft.Count == 0) return RedirectToAction(nameof(Index));
        audit.LogOrderConfirmation(draft, catalog.GetInstruments());
        ticket.Clear();
        TempData["Message"] = "Orden confirmada y registrada en auditoría.";
        return RedirectToAction(nameof(Index));
    }
}
