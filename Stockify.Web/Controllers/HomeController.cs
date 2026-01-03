using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;
using Stockify.Web.Models;

namespace Stockify.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductService _productService;
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(ILogger<HomeController> logger, IProductService productService, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _productService = productService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        var lowStockProducts = await _productService.GetLowStockProductsAsync(10);
        
        // Temel İstatistikler
        ViewBag.TotalProducts = products.Count();
        ViewBag.TotalStockValue = products.Sum(p => p.CurrentStock * p.PurchasePrice);
        ViewBag.LowStockCount = lowStockProducts.Count();
        ViewBag.LowStockProducts = lowStockProducts.Take(5);
        
        // Alış İstatistikleri
        var allPurchases = await _unitOfWork.Purchases.GetAllAsync();
        var thisMonthPurchases = allPurchases.Where(p => p.PurchaseDate.Month == DateTime.Now.Month && p.PurchaseDate.Year == DateTime.Now.Year);
        ViewBag.MonthlyPurchaseCount = thisMonthPurchases.Count();
        ViewBag.MonthlyPurchaseAmount = thisMonthPurchases.Sum(p => p.TotalAmount);
        
        // Satış İstatistikleri
        var allSales = await _unitOfWork.Sales.GetAllAsync();
        var thisMonthSales = allSales.Where(s => s.SaleDate.Month == DateTime.Now.Month && s.SaleDate.Year == DateTime.Now.Year);
        ViewBag.MonthlySalesCount = thisMonthSales.Count();
        ViewBag.MonthlySalesRevenue = thisMonthSales.Sum(s => s.NetAmount);
        
        // Ciro ve Kâr Hesaplamaları
        ViewBag.TotalRevenue = allSales.Sum(s => s.NetAmount);
        var totalSalesWithItems = await _unitOfWork.Sales.GetAllAsync();
        decimal totalProfit = 0;
        foreach (var sale in totalSalesWithItems)
        {
            var saleWithItems = await _unitOfWork.Sales.GetSaleWithItemsAsync(sale.Id);
            if (saleWithItems?.SaleItems != null)
            {
                foreach (var item in saleWithItems.SaleItems)
                {
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        var profit = (item.UnitPrice - product.PurchasePrice) * item.Quantity;
                        totalProfit += profit;
                    }
                }
            }
        }
        ViewBag.TotalProfit = totalProfit;
        ViewBag.MonthlyProfit = totalProfit > 0 ? totalProfit * 0.3m : 0; // Basit tahmin
        
        // Son 6 Ay Satış Trendi
        var last6MonthsSales = new List<decimal>();
        var last6MonthsLabels = new List<string>();
        for (int i = 5; i >= 0; i--)
        {
            var month = DateTime.Now.AddMonths(-i);
            var monthSales = allSales.Where(s => s.SaleDate.Month == month.Month && s.SaleDate.Year == month.Year).Sum(s => s.NetAmount);
            last6MonthsSales.Add(monthSales);
            last6MonthsLabels.Add(month.ToString("MMM yyyy"));
        }
        ViewBag.Last6MonthsSales = System.Text.Json.JsonSerializer.Serialize(last6MonthsSales);
        ViewBag.Last6MonthsLabels = System.Text.Json.JsonSerializer.Serialize(last6MonthsLabels);
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
