using ExampPractice.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ExampPractice.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class ProfessionController : Controller
    {
        private readonly IProfessionService _professionService;

        public ProfessionController(IProfessionService professionService)
        {
            _professionService = professionService;
        }

        public async Task<IActionResult> Index()
        {
            var professions = await _professionService.GetAllAdminAsync();
            return View(professions);
        }
        
        public async Task<IActionResult> Detail(int id)
        {
            var profession = await _professionService.GetByIdAsync(id);
            if (profession is null)
            {
                return NotFound();
            }

            return View(profession);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var profession = await _professionService.GetByIdAsync(id);

            if (profession is null)
            {
                return NotFound();
            }

            await _professionService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
