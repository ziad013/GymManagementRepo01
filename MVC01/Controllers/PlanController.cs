using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC01.Contexts;
using MVC01.Entities;
using MVC01.Repositories.Classes;
using MVC01.Repositories.Interfaces;
using MVC01.Services.Intrefaces;
using MVC01.ViewModels.Plans;

namespace MVC01.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModels = await _planService.GetAllPlansAsync(ct);
            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var planViewModel = await _planService.GetPlanToUpdateAsync(id,ct);

            if (planViewModel is null)  
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            
               return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel UpdatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
    
            var result = await _planService.UpdatePlanAsync(id,UpdatedPlan,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Fail to Update");
                return View(UpdatedPlan);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";

            return RedirectToAction(nameof(Index));
        }

    }
}
