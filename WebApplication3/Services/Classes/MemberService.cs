using WebApplication3.Entities;
using WebApplication3.Repositries;
using WebApplication3.ViewModels.MemberViewModels;

namespace WebApplication3.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateViewModel model, CancellationToken ct)
        {
            var CheckEmail = await _memberRepository.Check(m => m.Email == model.Email, ct);
            var CheckPhone = await _memberRepository.Check(m => m.Phone == model.Phone, ct);
            if (CheckEmail || CheckPhone)
            {
                return false;
            }

            var member = new Member()
            {
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DOB = model.DOB,
                CreatedAt = DateTime.UtcNow,
                Address = new Address()
                {
                    City = model.City,
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street
                },
                Name = model.FullName
            };

            bool result = await _memberRepository.CreateMemberAsync(member, ct);
            if (result)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public async Task<bool> DeleteMemberAsync(DeleteViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberDetailsasync(model.Id, now,ct);
            if (member is null)
                return false;

            bool hasActiveMembership = member.MemberSubscriptions.Any(m => m.StartDate <= now && m.EndDate > now);
            if (hasActiveMembership) { 
                    return false;
            }
            return  await _memberRepository.DeleteMemberAsync(member,ct);

        }

        public async Task<DeleteViewModel?> DeleteMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var result = await _memberRepository.GetMemberDetailsasync(id, now, ct);
            if (result is null)
                return null;
            bool hasActiveMembership = result.MemberSubscriptions.Any(m =>m.StartDate <= now && m.EndDate > now);
            var member = new DeleteViewModel()
            {
                Id = result.Id,
                HasActiveMembership = hasActiveMembership,
                Email = result.Email,
                Phone = result.Phone,
                Membership = hasActiveMembership ? "Active" : "Inactive",
                Name = result.Name,
                PlanName = result.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
            };

            return member;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);
            return members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }

        public async Task<UpdateMemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var result = await _memberRepository.GetMemberByIdAsync(id, ct);
            if (result is null)
                return null;

            var member = new UpdateMemberViewModel()
            {
                Email=result.Email,
                Phone=result.Phone,
                Id=result.Id,
                City = result.Address.City,
                Street = result.Address.Street,
                BuildingNumber = result.Address.BuildingNumber
            };

            return member;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsasync(int MemberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberDetailsasync(MemberId, now, ct);

            if (member is null)
            {
                return null;
            }
            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DOB.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.City} - {member.Address.Street}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.StartDate <= now ? "Active" : "Upcoming"

            };
            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member=await _memberRepository.GetMemberByIdAsync(model.Id, ct);
            if(member is null)
                return false;
            var CheckEmail = await _memberRepository.Check(m => m.Email == model.Email && m.Id!=model.Id, ct);
            var CheckPhone = await _memberRepository.Check(m => m.Phone == model.Phone && m.Id!=model.Id, ct);
            if (CheckEmail || CheckPhone)
            {
                return false;
            }

            return   await _memberRepository.UpdateMemberAsync(model, ct);
        }
    }
}
