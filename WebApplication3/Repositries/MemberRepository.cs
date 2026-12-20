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

        public async Task<Member?> GetMemberDetailsasync([FromRoute]int id,DateTime now, CancellationToken ct = default)
        {
           return await  _dbContext.members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                .Where(ms => ms.EndDate>now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id , ct);
         
        }
    }
}
