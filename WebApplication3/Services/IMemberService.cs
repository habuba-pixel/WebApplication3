using WebApplication3.Entities;
using WebApplication3.ViewModels.MemberViewModels;

namespace WebApplication3.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct=default);

        Task<MemberDetailsViewModel?> GetMemberDetailsasync(int MemberId,CancellationToken ct=default);

    }
}
