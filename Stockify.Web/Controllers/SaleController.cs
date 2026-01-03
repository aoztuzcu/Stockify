using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stockify.Application.DTOs;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;

namespace Stockify.Web.Controllers;

public class SaleController : Controller
{
    private readonly ISaleService _saleService;
    private readonly IUnitOfWork _unitOfWork;

    public SaleController(ISaleService saleService, IUnitOfWork unitOfWork)
    {
        _saleService = saleService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var sales = await _saleService.GetAllSalesAsync();
        return View(sales);
    }

    public async Task<IActionResult> Details(int id)
    {
        var sale = await _saleService.GetSaleByIdAsync(id);
        if (sale == null) return NotFound();
        return View(sale);
    }

    public async Task<IActionResult> Create()
    {
        await LoadProducts();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetProductByBarcode(string barcode)
    {
        if (string.IsNullOrEmpty(barcode))
        {
            return Json(new { success = false, message = "Barkod boş olamaz!" });
        }

        var product = await _unitOfWork.Products.GetByBarcodeAsync(barcode);
        if (product == null)
        {
            return Json(new { success = false, message = "Barkod bulunamadı!" });
        }

        return Json(new
        {
            success = true,
            productId = product.Id,
            productName = product.Name,
            barcode = product.Barcode,
            salePrice = product.SalePrice,
            currentStock = product.CurrentStock,
            unit = product.Unit
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetProductDetails(int productId)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null)
        {
            return Json(new { success = false, message = "Ürün bulunamadı!" });
        }

        return Json(new
        {
            success = true,
            productId = product.Id,
            productName = product.Name,
            salePrice = product.SalePrice,
            currentStock = product.CurrentStock,
            unit = product.Unit
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleDto model, string ItemsJson)
    {
        if (!string.IsNullOrEmpty(ItemsJson))
        {
            model.Items = System.Text.Json.JsonSerializer.Deserialize<List<SaleItemDto>>(ItemsJson) ?? new List<SaleItemDto>();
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
                await _saleService.CreateSaleAsync(model);
                TempData["Success"] = "Satış kaydı başarıyla eklendi!";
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
        var sale = await _saleService.GetSaleByIdAsync(id);
        if (sale == null) return NotFound();
        
        await LoadProducts();
        return View(sale);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SaleDto model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _saleService.UpdateSaleAsync(model);
                TempData["Success"] = "Satış kaydı başarıyla güncellendi!";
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
        var sale = await _saleService.GetSaleByIdAsync(id);
        if (sale == null) return NotFound();
        return View(sale);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _saleService.DeleteSaleAsync(id);
            TempData["Success"] = "Satış kaydı başarıyla silindi!";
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
