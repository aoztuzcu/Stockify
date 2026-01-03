using Microsoft.AspNetCore.Mvc;
using Stockify.Application.DTOs;
using Stockify.Application.Services;

namespace Stockify.Web.Controllers;

public class GroupCodeController : Controller
{
    private readonly IGroupCodeService _groupCodeService;

    public GroupCodeController(IGroupCodeService groupCodeService)
    {
        _groupCodeService = groupCodeService;
    }

    public async Task<IActionResult> Index()
    {
        var groupCodes = await _groupCodeService.GetAllGroupCodesAsync();
        return View(groupCodes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var groupCode = await _groupCodeService.GetGroupCodeByIdAsync(id);
        if (groupCode == null) return NotFound();
        return View(groupCode);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GroupCodeDto model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _groupCodeService.CreateGroupCodeAsync(model);
                TempData["Success"] = "Grup kodu başarıyla eklendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var groupCode = await _groupCodeService.GetGroupCodeByIdAsync(id);
        if (groupCode == null) return NotFound();
        return View(groupCode);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GroupCodeDto model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _groupCodeService.UpdateGroupCodeAsync(model);
                TempData["Success"] = "Grup kodu başarıyla güncellendi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata: " + ex.Message);
            }
        }
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var groupCode = await _groupCodeService.GetGroupCodeByIdAsync(id);
        if (groupCode == null) return NotFound();
        return View(groupCode);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _groupCodeService.DeleteGroupCodeAsync(id);
            TempData["Success"] = "Grup kodu başarıyla silindi!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Hata: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
