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
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMemberAsync(ct);
            return members.Select(m => new MemberViewModel()
            {
                Id=m.Id,
                Name=m.Name,
                Email=m.Email,
                Phone=m.Phone,
                Gender=m.Gender.ToString()
            });
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsasync(int MemberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberDetailsasync(MemberId,now, ct);

            if (member is null) { 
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
                MembershipStartDate=member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus=member.MemberSubscriptions.FirstOrDefault()?.StartDate<=now?"Active" : "Upcoming"

            };
            return memberViewModel;
        }
    }
}
