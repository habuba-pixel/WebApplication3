using Microsoft.AspNetCore.Mvc;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct=default);
        public Task<UpdatePlanViewModel?> GetPlanToUpdateAsync([FromRoute]int id, CancellationToken ct=default);
        public Task<bool> UpdatePlanAsync(int id ,UpdatePlanViewModel updatePlanView, CancellationToken ct);
        Task<bool> ToggleStatus([FromRoute]int id, CancellationToken ct =default);
    }
}
