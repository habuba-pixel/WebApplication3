using Microsoft.AspNetCore.Mvc;
using WebApplication3.Repositries;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModels.PlanViewModels;

namespace WebApplication3.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositrory _planRepositrory;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepositrory planRepositrory, IMembershipRepository membershipRepository)
        {
            _planRepositrory = planRepositrory;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans= await _planRepositrory.GetAllPlansAsync(ct);
            var PlanViewModel=plans.Select(p => new PlanViewModel
            {
                Id= p.Id,
                Description= p.Description,
                Name= p.Name,
                Price= p.Price,
                DurationDays= p.DurationDays,
                IsActive= p.IsActive
            });

            return PlanViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync([FromRoute]int id, CancellationToken ct)
        {
            if (id <= 0)
                return null;

            var plan=await _planRepositrory.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return null;

            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);

            if (hasActiveMembership)
                return null;

            var PlanViewModel = new UpdatePlanViewModel()
            {
                Id = id,
                Description= plan.Description,
                DurationDays= plan.DurationDays,
                Name= plan.Name,
                Price = plan.Price
            };

            return PlanViewModel;
        }


        public async Task<bool> UpdatePlanAsync(int id ,UpdatePlanViewModel updatePlanView, CancellationToken ct)
        {

            var Oldplan = await _planRepositrory.GetPlanByIdAsync(id, ct);

            if (Oldplan == null || !Oldplan.IsActive)
            {
                return false;
            }

            var hasActiveMembership = await HasMembership(id, ct);

            if (hasActiveMembership)
            {
                return false;
            }
            bool result = await _planRepositrory.UpdatePlanByIdAsync(updatePlanView, ct);

            if (result)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        private  Task<bool> HasMembership(int id, CancellationToken ct=default)
        {
            return _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
        }

        public async Task<bool> ToggleStatus([FromRoute] int id,CancellationToken ct)
        {
            var result =await _planRepositrory.GetPlanByIdAsync(id,ct);
            if (result is null)
                return false;
            if (result.IsActive &&await HasMembership(id,ct))
            {
                return false;
            }

            result.IsActive = !result.IsActive;
            result.UpdatedAt = DateTime.UtcNow;


            return await _planRepositrory.SaveChangesAsync(ct);
        }


    }
}
