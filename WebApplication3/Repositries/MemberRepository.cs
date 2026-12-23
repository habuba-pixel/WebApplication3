using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.ViewModels.MemberViewModels;
namespace WebApplication3.Repositries
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbcontext _dbContext;

        public MemberRepository(GymDbcontext context)
        {
            _dbContext = context;
        }

        public async Task<bool> Check(Expression<Func<Member, bool>> ex, CancellationToken ct = default)
        {
            return await _dbContext.members.AnyAsync(ex, ct);
        }

        public async Task<bool> CreateMemberAsync(Member member, CancellationToken ct = default)
        {
            await _dbContext.members.AddAsync(member, ct);
            try
            {
                var result = await _dbContext.SaveChangesAsync(ct);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return false;
            }

        }

        public async Task<bool> DeleteMemberAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.members.Remove(member);
            var result = await _dbContext.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default)
        => await _dbContext.members.AsNoTracking().ToListAsync(ct);

        public async Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.members.FindAsync([id], ct);
        }

        public async Task<Member?> GetMemberDetailsasync([FromRoute] int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.members.AsNoTracking()
                 .Include(m => m.MemberSubscriptions
                 .Where(ms => ms.EndDate > now)
                 .OrderBy(ms => ms.StartDate)
                 .Take(1))
                 .ThenInclude(ms => ms.Plan)
                 .FirstOrDefaultAsync(m => m.Id == id, ct);

        }

        public async Task<bool> UpdateMemberAsync(UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _dbContext.members.FindAsync(new object[] { model.Id }, ct);
            if (member is null)
                return false;

            if (member.Email == model.Email &&
            member.Phone == model.Phone &&
            member.Address.City == model.City &&
            member.Address.Street == model.Street &&
            member.Address.BuildingNumber == model.BuildingNumber)
            {
                return false;
            }

            member.Phone = model.Phone;
            member.Email = model.Email;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.UpdatedAt = DateTime.UtcNow;

            try
            {
                var result = await _dbContext.SaveChangesAsync(ct);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return false;
            }

        }
    }
}
