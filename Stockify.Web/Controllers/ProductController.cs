using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stockify.Application.DTOs;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;

namespace Stockify.Web.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly IUnitOfWork _unitOfWork;

    public ProductController(IProductService productService, IUnitOfWork unitOfWork)
    {
        _productService = productService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _productService.CreateProductAsync(model);
                TempData["Success"] = "Ürün başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadSelectLists();
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        
        await LoadSelectLists();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductDto model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _productService.UpdateProductAsync(model);
                TempData["Success"] = "Ürün başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadSelectLists();
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _productService.DeleteProductAsync(id);
            TempData["Success"] = "Ürün başarıyla silindi!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Hata: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> SearchByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Json(new { success = false, message = "Barkod boş olamaz" });

        var product = await _productService.GetProductByBarcodeAsync(barcode);
        if (product == null)
            return Json(new { success = false, message = "Ürün bulunamadı" });

        return Json(new { success = true, product });
    }

    private async Task LoadSelectLists()
    {
        var groupCodes = await _unitOfWork.GroupCodes.GetActiveGroupCodesAsync();
        var subGroupCodes = await _unitOfWork.SubGroupCodes.GetActiveSubGroupCodesAsync();

        ViewBag.GroupCodes = new SelectList(groupCodes, "Id", "Name");
        ViewBag.SubGroupCodes = new SelectList(subGroupCodes, "Id", "Name");
    }
}
