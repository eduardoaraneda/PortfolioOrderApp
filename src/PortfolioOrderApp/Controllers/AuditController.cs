using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Infrastructure;

namespace PortfolioOrderApp.Controllers;

public sealed class AuditController(ComplianceAuditLogger audit) : Controller
{
    public IActionResult Index() => View(audit.GetAll());
}
