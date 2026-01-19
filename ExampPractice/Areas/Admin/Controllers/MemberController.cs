using ExampPractice.Services.Interfaces;
using ExampPractice.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ExampPractice.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IProfessionService _professionService;


        public MemberController(IMemberService memberService, IProfessionService professionService)
        {
            _memberService = memberService;
            _professionService = professionService;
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

        public async Task<IActionResult> Delete(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member is null)
            {
                return NotFound();
            }

            await _memberService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Profession = await _professionService.GetAllSelectedItems();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MemberCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Profession = await _professionService.GetAllSelectedItems();
                return View(model);
            }

            await _memberService.CreateAsync(model);

            return RedirectToAction(nameof(Index));
           
        }

    }
}
