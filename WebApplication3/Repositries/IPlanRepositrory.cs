using WebApplication3.Entities;

namespace WebApplication3.Repositries
{
    public interface IPlanRepositrory
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct= default);
    }
}
