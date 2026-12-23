using WebApplication3.Entities;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Repositries
{
    public interface IPlanRepositrory
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct= default);
        Task<bool> UpdatePlanByIdAsync(UpdatePlanViewModel plan, CancellationToken ct = default);
        Task<bool> SaveChangesAsync(CancellationToken ct = default);
    }
}
