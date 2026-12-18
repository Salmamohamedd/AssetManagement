using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using AssetManagement.DAL.Models.IdentityModule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AssetManagement.PL.Controllers
{
    [Authorize]
    public class AssetsController(IAssetService _assets, ILocationService _locations) : Controller
    {
        private async Task LoadLocationsAsync(int? selectedId = null)
        {
            var locations = await _locations.GetAllAsync();
            ViewBag.Locations = new SelectList(locations, "Id", "Name", selectedId);
        }

        public async Task<IActionResult> Index() => View(await _assets.GetAllAsync());

        public async Task<IActionResult> Details(int id)
        {
            var assets = await _assets.GetByIdAsync(id);
            if (assets is null) return NotFound();
            return View(assets);
        }

        [HttpGet]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Create()
        {
            await LoadLocationsAsync();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Create(AssetDto dto)
        {
            if(await _assets.CodeExistsAsync(dto.Code))
            {
                ModelState.AddModelError(nameof(dto.Code), "This code is already in use.");
            }
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please correct the errors and try again.");
                await LoadLocationsAsync(dto.LocationId);
                return View(dto);
            }
            await _assets.CreateAsync(dto);
            TempData["Success"] = "Asset created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var asset = await _assets.GetByIdAsync(id.Value);
            if (asset is null) return NotFound();
            await LoadLocationsAsync(asset.LocationId);
            return View(asset);
        }
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Edit(AssetDto dto)
        {
            if (await _assets.CodeExistsAsync(dto.Code, dto.Id))
            {
                ModelState.AddModelError(nameof(dto.Code), "This code is already in use.");
            }
            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(dto.LocationId);
                return View(dto);
            }
            await _assets.UpdateAsync(dto);
            TempData["Success"] = "Asset updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var asset = await _assets.GetByIdAsync(id);
            if (asset is null) return NotFound();
            return View(asset);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _assets.DeleteAsync(id);
            if(deleted)
                TempData["Success"] = "Asset deleted successfully.";
            else
                TempData["Error"] = "Asset could not be deleted. It may still have work orders.";
            return RedirectToAction(nameof(Index));
        }
    }
}
