using WebApplication3.Entities;
namespace WebApplication3.Repositries
{
    public interface IMemberRepository
    {

        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct=default);
        Task<Member?> GetMemberDetailsasync(int id ,DateTime date, CancellationToken ct=default);
    }
}
