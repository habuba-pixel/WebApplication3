using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Repositries
{
    public class PlanRepository : IPlanRepositrory
    {
        private readonly GymDbcontext Context;
        public PlanRepository(GymDbcontext context)
        {
            Context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        => await Context.plans.AsNoTracking().ToListAsync();

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await Context.plans.FindAsync([id], ct);
        }

        public async Task<bool> UpdatePlanByIdAsync(UpdatePlanViewModel plan, CancellationToken ct = default)
        {
            var existingPlan = await Context.plans.FindAsync(new object[] { plan.Id }, ct);

            if (existingPlan == null)
            {
                return false;
            }
            
            

            if (existingPlan.Name == plan.Name &&
       existingPlan.Price == plan.Price &&
       existingPlan.Description == plan.Description &&
       existingPlan.DurationDays == plan.DurationDays)
            {
                return false;
            }

            existingPlan.Name = plan.Name;
            existingPlan.Price = plan.Price;
            existingPlan.Description = plan.Description;
            existingPlan.DurationDays = plan.DurationDays;
            existingPlan.UpdatedAt = DateTime.UtcNow;

            try
            {
                var result = await Context.SaveChangesAsync(ct);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return false;
            }

        }

        public async Task<bool> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                var result = await Context.SaveChangesAsync(ct);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
    }
}
