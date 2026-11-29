using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
using WebApplication3.Repositries;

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
            var Message = TempData["ErrorMessage"];
            var plans = await _planRepositrory.GetAllPlansAsync();
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct)
        {
            if (id <=0)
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


            var hasActiveMembership =await _membershipRepository.AnyAsync(m => m.PlanId==id && m.EndDate > DateTime.UtcNow , ct);

            if (hasActiveMembership)
                
                    return RedirectToAction(nameof(Index));
               
            return View(plan);
        }
    }
}
