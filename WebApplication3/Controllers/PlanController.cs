using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.Repositries;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
           
            var planViewModel=await _planService.GetAllPlansAsync(ct);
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
            var planResult=await _planService.GetPlanToUpdateAsync(id);

            if (planResult == null) {
                TempData["ErrorMessage"] = "Plan Can Not Be Updated";
                return RedirectToAction(nameof(Index)) ;
            }

            return View(planResult);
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

            bool result=await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Succesfully";
                return RedirectToAction(nameof(Index));
            }else
            {
                ModelState.AddModelError(string.Empty , "No changes were made");
                return View(updatedPlan);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute]int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

           var result=await _planService.ToggleStatus(id,ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status does not change";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
