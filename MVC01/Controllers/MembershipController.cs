using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC01.Services.Intrefaces;
using MVC01.ViewModels.Membership;

namespace MVC01.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {

        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _membershipService.GetAllMembershipsAsync(ct));



        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Can not create the membership");
            }

            await PopulateDropDownAsync(ct);
            return View(model);
        }



        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(
                await _membershipService.GetPlansForDropDownAsync(ct),
                "Id",
                "Name");

            ViewBag.Members = new SelectList(
                await _membershipService.GetMembersForDropDownAsync(ct),
                "Id",
                "Name");
        }



        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled";
            else
                TempData["ErrorMessage"] = "Can not cancel the membership";

            return RedirectToAction(nameof(Index));
        }
    }
}
