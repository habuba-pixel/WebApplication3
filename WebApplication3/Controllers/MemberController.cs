using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication3.Repositries;
using WebApplication3.Services;
using WebApplication3.ViewModels.MemberViewModels;

namespace WebApplication3.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
              }


        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsasync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member); 
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel member,CancellationToken ct)
        {
            if (!ModelState.IsValid) {
                return View(member);
            }
            
            bool result=await _memberService.CreateMemberAsync(member, ct);

            if (!result) {
                ModelState.AddModelError("", "Email or Phone already exists");
                return View(member);
               
            }
            else
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result =await _memberService.DeleteMemberDetailsAsync(id, ct);
            if(result is null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }


        [HttpPost]

        public async Task<IActionResult> Delete(DeleteViewModel model, CancellationToken ct)
        {
            var member = await _memberService.DeleteMemberAsync(model, ct);
            if (member)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Member Can not Be Deleted");
                return RedirectToAction(nameof(Delete), new { id = model.Id });
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id , CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Member Can not Be Updated";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.GetMemberByIdAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Can Not Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        [HttpPost]

        public  async Task<IActionResult> Edit( UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Email or Phone is already used by another member.");
                return View(model);
            }

            bool result=await _memberService.UpdateMemberAsync( model, ct);

            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return View(model);

        }
    }
}
