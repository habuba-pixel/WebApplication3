using Microsoft.EntityFrameworkCore;
using WebApplication3.Entities;
using WebApplication3.Contexts;
using Microsoft.AspNetCore.Mvc;
namespace WebApplication3.Repositries
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbcontext _dbContext;

       public MemberRepository(GymDbcontext context)
        {
            _dbContext = context;
        }
        
        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct=default)
        => await _dbContext.members.AsNoTracking().ToListAsync(ct);

        public async Task<Member?> GetMemberDetailsasync([FromRoute]int id, CancellationToken ct = default)
        {
            var result= await _dbContext.members.Include(m => m.MemberSubscriptions).FirstOrDefaultAsync(m => m.Id==id, ct);
            if (result == null)
            {
                return null;
            }
            return result;
        }
    }
}
