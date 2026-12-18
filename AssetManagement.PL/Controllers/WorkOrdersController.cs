using AssetManagement.BLL.DTOs;
using AssetManagement.BLL.Services.Interfaces;
using AssetManagement.DAL.Models.IdentityModule;
using AssetManagement.DAL.Models.WorkOrderModule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AssetManagement.PL.Controllers
{
    [Authorize]
    public class WorkOrdersController(IWorkOrderService _workOrders, IAssetService _assets, UserManager<ApplicationUser> _userManager) : Controller
    {
        private async Task LoadAssetsAsync(int? selectedId = null)
        {
            var assets = (await _assets.GetAllAsync())
                .Select(a => new { a.Id, Text = $"{a.Code} - {a.Name}" });
            ViewBag.Assets = new SelectList(assets, "Id", "Text", selectedId);
        }

        public async Task<IActionResult> Index() => View(await _workOrders.GetAllAsync());

        public async Task<IActionResult> Details(int id)
        {
            var order = await _workOrders.GetByIdAsync(id);
            if (order is null) return NotFound();

            var technicians = await _userManager.GetUsersInRoleAsync(ApplicationRoles.Technician);
            ViewBag.Technicians = new SelectList(
                technicians.Select(t => new { t.Id, Name = $"{t.FirstName} {t.LastName}" }), "Id", "Name");
            return View(order);
        }

        [HttpGet]
        [Authorize(Roles = $"{ApplicationRoles.Admin}, {ApplicationRoles.Requester}")]
        public async Task<IActionResult> Create()
        {
            await LoadAssetsAsync();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{ApplicationRoles.Admin}, {ApplicationRoles.Requester}")]
        public async Task<IActionResult> Create(WorkOrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Please correct the errors and try again.");
                await LoadAssetsAsync(dto.AssetId);
                return View(dto);
            }
            if (!await _workOrders.CreateAsync(dto))
            {
                ModelState.AddModelError(nameof(dto.AssetId), "The selected asset does not exist.");
                await LoadAssetsAsync(dto.AssetId);
                return View(dto);
            }
            TempData["Success"] = "Work order created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();

            var order = await _workOrders.GetByIdAsync(id.Value);
            if (order is null) return NotFound();

            if(order.Status == WorkOrderStatus.Completed)
            {
                TempData["Error"] = "A completed work order cannot be edited.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(order);
        }
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Edit(WorkOrderDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var updated = await _workOrders.UpdateAsync(dto);
            if (!updated)
            {
                TempData["Error"] = "The work order couldn't be updated. It may be completed or missing.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Work order updated successfully!";
            return RedirectToAction(nameof(Details), new {id = dto.Id});
        }


        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = $"{ApplicationRoles.Admin}, {ApplicationRoles.Requester}")]
        public async Task<IActionResult> ChangeStatus(int id, WorkOrderStatus newStatus)
        {
            var (success, error) = await _workOrders.ChangeStatusAsync(id, newStatus);


            if (success)
                TempData["Success"] = $"Status changed to {newStatus}.";
            else
                TempData["Error"] = error;
            return RedirectToAction(nameof(Details), new {id});
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Assign(int id, string technicianId)
        {
            var tech = await _userManager.FindByIdAsync(technicianId);
            if (tech is null || !await _userManager.IsInRoleAsync(tech, ApplicationRoles.Technician))
            {
                TempData["Error"] = "Please choose a valid technician";
                return RedirectToAction(nameof(Details), new { id });
            }

            var ok = await _workOrders.AssignAsync(id, technicianId);
            TempData[ok ? "Success" : "Error"] = ok ? "Technician assigned." : "Could not assign this work order.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
