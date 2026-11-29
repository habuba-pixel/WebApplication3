using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
using WebApplication3.Entities;

namespace WebApplication3.Repositries
{
    public class PlanRepository : IPlanRepositrory
    {
        private readonly GymDbcontext Context;
        public PlanRepository(GymDbcontext context)
        {
            Context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default)
        => await Context.plans.AsNoTracking().ToListAsync();

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
          return await  Context.plans.FindAsync([id], ct);
        }
    }
}
