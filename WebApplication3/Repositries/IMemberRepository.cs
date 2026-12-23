using System.Linq.Expressions;
using WebApplication3.Entities;
using WebApplication3.ViewModels.MemberViewModels;
namespace WebApplication3.Repositries
{
    public interface IMemberRepository
    {

        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct=default);
        Task<Member?> GetMemberDetailsasync(int id ,DateTime date, CancellationToken ct=default);
        Task<bool> CreateMemberAsync(Member member, CancellationToken ct = default);
        Task<bool> Check(Expression<Func<Member, bool>> ex, CancellationToken ct = default);
        Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(Member member , CancellationToken ct=default);
        Task<bool> UpdateMemberAsync(UpdateMemberViewModel model, CancellationToken ct=default);
    }
}
