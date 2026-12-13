using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Controllers;

public sealed class DepositsController(DepositRequestService deposits) : Controller
{
    public IActionResult Index() => View(deposits.GetAll());

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Create(decimal amount, IFormFile? receiptFile, CancellationToken cancellationToken)
    {
        var result = await deposits.TryCreateDepositAsync(amount, receiptFile, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(nameof(receiptFile), result.Error);
            return View("Index", deposits.GetAll());
        }
        TempData["Message"] = "Depósito solicitado. Quedó pendiente de validación.";
        return RedirectToAction(nameof(Index));
    }
}
