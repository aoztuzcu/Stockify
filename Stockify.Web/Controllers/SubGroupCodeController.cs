using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stockify.Application.DTOs;
using Stockify.Application.Services;
using Stockify.Domain.Interfaces;

namespace Stockify.Web.Controllers;

public class SubGroupCodeController : Controller
{
    private readonly ISubGroupCodeService _subGroupCodeService;
    private readonly IUnitOfWork _unitOfWork;

    public SubGroupCodeController(ISubGroupCodeService subGroupCodeService, IUnitOfWork unitOfWork)
    {
        _subGroupCodeService = subGroupCodeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var subGroupCodes = await _subGroupCodeService.GetAllSubGroupCodesAsync();
        return View(subGroupCodes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var subGroupCode = await _subGroupCodeService.GetSubGroupCodeByIdAsync(id);
        if (subGroupCode == null) return NotFound();
        return View(subGroupCode);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGroupCodes();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubGroupCodeDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _subGroupCodeService.CreateSubGroupCodeAsync(model);
                TempData["Success"] = "Alt grup kodu başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadGroupCodes();
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var subGroupCode = await _subGroupCodeService.GetSubGroupCodeByIdAsync(id);
        if (subGroupCode == null) return NotFound();
        
        await LoadGroupCodes();
        return View(subGroupCode);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SubGroupCodeDto model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _subGroupCodeService.UpdateSubGroupCodeAsync(model);
                TempData["Success"] = "Alt grup kodu başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        await LoadGroupCodes();
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var subGroupCode = await _subGroupCodeService.GetSubGroupCodeByIdAsync(id);
        if (subGroupCode == null) return NotFound();
        return View(subGroupCode);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _subGroupCodeService.DeleteSubGroupCodeAsync(id);
            TempData["Success"] = "Alt grup kodu başarıyla silindi!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Hata: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetByGroupCode(int groupCodeId)
    {
        var subGroupCodes = await _subGroupCodeService.GetSubGroupCodesByGroupIdAsync(groupCodeId);
        return Json(subGroupCodes);
    }

    private async Task LoadGroupCodes()
    {
        var groupCodes = await _unitOfWork.GroupCodes.GetActiveGroupCodesAsync();
        ViewBag.GroupCodes = new SelectList(groupCodes, "Id", "Name");
    }
}
