using WebApplication3.Entities;
using WebApplication3.ViewModels.MemberViewModels;

namespace WebApplication3.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct=default);

        Task<MemberDetailsViewModel?> GetMemberDetailsasync(int MemberId,CancellationToken ct=default);
        Task<bool> CreateMemberAsync(CreateViewModel model,CancellationToken ct);
        Task<DeleteViewModel?> DeleteMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(DeleteViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(UpdateMemberViewModel model,CancellationToken ct = default);

    }
}
