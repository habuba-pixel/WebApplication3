using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication3.Contexts;
using WebApplication3.Entities;

namespace WebApplication3.Repositries
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbcontext _context;
        public MembershipRepository(GymDbcontext dbcontext)
        {
            _context= dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> condition, CancellationToken ct)
        {
            return await _context.memberships.AnyAsync(condition, ct);
        }
    }
}
