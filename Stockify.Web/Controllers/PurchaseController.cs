using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stockify.Application.DTOs;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;

namespace Stockify.Web.Controllers;

public class PurchaseController : Controller
{
    private readonly IPurchaseService _purchaseService;
    private readonly IUnitOfWork _unitOfWork;

    public PurchaseController(IPurchaseService purchaseService, IUnitOfWork unitOfWork)
    {
        _purchaseService = purchaseService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var purchases = await _purchaseService.GetAllPurchasesAsync();
        return View(purchases);
    }

    public async Task<IActionResult> Details(int id)
    {
        var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
        if (purchase == null) return NotFound();
        return View(purchase);
    }

    public async Task<IActionResult> Create()
    {
        await LoadProducts();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseDto model, string ItemsJson)
    {
        if (!string.IsNullOrEmpty(ItemsJson))
        {
            model.Items = System.Text.Json.JsonSerializer.Deserialize<List<PurchaseItemDto>>(ItemsJson) ?? new List<PurchaseItemDto>();
        }

        if (model.Items == null || !model.Items.Any())
        {
            ModelState.AddModelError("", "En az bir ürün eklemelisiniz!");
            await LoadProducts();
            return View(model);
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _purchaseService.CreatePurchaseAsync(model);
                TempData["Success"] = "Alış kaydı başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadProducts();
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
        if (purchase == null) return NotFound();
        
        await LoadProducts();
        return View(purchase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PurchaseDto model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _purchaseService.UpdatePurchaseAsync(model);
                TempData["Success"] = "Alış kaydı başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadProducts();
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
        if (purchase == null) return NotFound();
        return View(purchase);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _purchaseService.DeletePurchaseAsync(id);
            TempData["Success"] = "Alış kaydı başarıyla silindi!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Hata: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadProducts()
    {
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = new SelectList(products, "Id", "Name");
    }
}
