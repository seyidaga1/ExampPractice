using ExampPractice.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ExampPractice.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllAdminAsync();
            return View(members);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var member = await _memberService.GetByIdAsync(id);

            if (member is null)
            {
                return NotFound();
            }

            return View(member);
        }
    }
}
