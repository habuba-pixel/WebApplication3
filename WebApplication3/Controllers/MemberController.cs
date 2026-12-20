using Microsoft.AspNetCore.Mvc;
using WebApplication3.Repositries;

namespace WebApplication3.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberRepository _memberRepository;

        public MemberController(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IActionResult> Index()
        {
            var members=await _memberRepository.GetAllMemberAsync();
            return View(members);
        }

        //public async Task<IActionResult> Details([FromRoute]int Id ,CancellationToken ct)
        //{
            
        //}



    }
}
