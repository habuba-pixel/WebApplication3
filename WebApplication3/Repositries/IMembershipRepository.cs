using System.Linq.Expressions;
using WebApplication3.Entities;

namespace WebApplication3.Repositries
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership,bool>> condition, CancellationToken ct);
    
    }
}
