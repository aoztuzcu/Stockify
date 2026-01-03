using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stockify.Application.DTOs;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;

namespace Stockify.Web.Controllers;

public class ReportController : Controller
{
    private readonly IReportService _reportService;
    private readonly IUnitOfWork _unitOfWork;

    public ReportController(IReportService reportService, IUnitOfWork unitOfWork)
    {
        _reportService = reportService;
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> SalesByGroup(SalesReportFilterDto? filter)
    {
        if (filter == null)
        {
            filter = new SalesReportFilterDto
            {
                StartDate = DateTime.Now.AddMonths(-1),
                EndDate = DateTime.Now
            };
        }

        await LoadFilters();

        IEnumerable<SalesReportDto> reports = new List<SalesReportDto>();

        if (Request.Method == "POST" || Request.Query.ContainsKey("generate"))
        {
            reports = await _reportService.GetSalesByGroupCodeAsync(
                filter.StartDate,
                filter.EndDate,
                filter.GroupCodeId,
                filter.SubGroupCodeId
            );
        }

        ViewBag.Filter = filter;
        return View(reports);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SalesByGroupPost(SalesReportFilterDto filter)
    {
        await LoadFilters();

        var reports = await _reportService.GetSalesByGroupCodeAsync(
            filter.StartDate,
            filter.EndDate,
            filter.GroupCodeId,
            filter.SubGroupCodeId
        );

        ViewBag.Filter = filter;
        return View("SalesByGroup", reports);
    }

    [HttpGet]
    public async Task<IActionResult> GetSubGroupsByGroup(int groupCodeId)
    {
        var subGroups = await _unitOfWork.SubGroupCodes.GetByGroupCodeIdAsync(groupCodeId);
        var selectList = subGroups.Select(sg => new { id = sg.Id, name = sg.Name }).ToList();
        return Json(selectList);
    }

    private async Task LoadFilters()
    {
        var groupCodes = await _unitOfWork.GroupCodes.GetAllAsync();
        var subGroupCodes = await _unitOfWork.SubGroupCodes.GetAllAsync();

        ViewBag.GroupCodes = new SelectList(groupCodes, "Id", "Name");
        ViewBag.SubGroupCodes = new SelectList(subGroupCodes, "Id", "Name");
    }
}
