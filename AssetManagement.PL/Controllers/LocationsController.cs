using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.PL.Controllers
{
    public class LocationsController(ILocationService _service) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var location = await _service.GetByIdAsync(id);
            if (location == null) return NotFound();
            return View(location);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LocationDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _service.CreateAsync(dto);
            TempData["Success"] = "Location Created!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var location = await _service.GetByIdAsync(id);
            if (location is null) return NotFound();
            return View(location);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LocationDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var updated = await _service.UpdateAsync(dto);
            if(!updated) return NotFound();

            TempData["Success"] = "Location Updated!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var location = await _service.GetByIdAsync(id);
            if (location is null) return NotFound();
            return View(location);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(LocationDto dto)
        {
            var deleted = await _service.DeleteAsync(dto.Id);
            if (deleted) 
                TempData["Success"] = "Location Deleted!";
            else
                TempData["Error"] = "Location could not be deleted. It may still have assets.";
            return RedirectToAction(nameof(Index));
        }
    }
}
