using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;

namespace WebApplication3.Controllers
{
    public class PlanController : Controller
    { 
    private readonly GymDbcontext _dbcontext = new GymDbcontext();
       public async Task<IActionResult> Index()
        {
            var plans = await _dbcontext.plans.ToListAsync();
            return View(plans);
        }
    }
}
