using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.Repositries;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepositrory _planRepositrory;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepositrory planRepositrory, IMembershipRepository membershipRepository)
        {
            _planRepositrory = planRepositrory;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepositrory.GetAllPlansAsync();
            var planViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
            
            return View(planViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {

                TempData["ErrorMessage"] = "Plan can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            var plan = await _planRepositrory.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            if (!plan.IsActive)
            {

                TempData["ErrorMessage"] = "Plan can not be Edited";
                return RedirectToAction(nameof(Index));
            }


            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId==id && m.EndDate > DateTime.UtcNow, ct);


            if (hasActiveMembership)

                return RedirectToAction(nameof(Index));

            var planViewModel = new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays=plan.DurationDays,
                Price=plan.Price
            };


            return View(planViewModel);
        }


        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) {
                return View(updatedPlan);
            }

            if (id <= 0) {
                return RedirectToAction(nameof(Index));
            }

            var Oldplan = await _planRepositrory.GetPlanByIdAsync(id, ct);

            if(Oldplan == null || !Oldplan.IsActive)
            {
                TempData["errorMessage"] = "Can not Edit this Plan";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
            {
                TempData["errorMessage"] = "Can not Edit this Plan";
                return RedirectToAction(nameof(Index));
            }

            bool result = await _planRepositrory.UpdatePlanByIdAsync(updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Succesfully";
                updatedPlan.UpdatedAt = DateTime.Now;
                return RedirectToAction(nameof(Index));
            }else
            {
                ModelState.AddModelError(string.Empty , "No changes were made");
                return View(updatedPlan);
            }
        }
    }
}
