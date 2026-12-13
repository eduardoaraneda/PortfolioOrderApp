using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Controllers;

public sealed class InstrumentsController(InstrumentCatalogService catalog) : Controller
{
    public IActionResult Index() => View(catalog.GetInstruments());
}
