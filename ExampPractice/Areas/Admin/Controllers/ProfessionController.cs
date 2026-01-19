using ExampPractice.Services.Interfaces;
using ExampPractice.ViewModels.Profession;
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

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost] 
        public async Task<IActionResult> Create(ProfessionCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }



            await _professionService.CreateAsync(model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var profession = await _professionService.GetByIdAsync(id);

            if (profession is null) return NotFound();

            return View(new ProfessionUpdateVM
            {
                Name = profession.Name
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id,ProfessionUpdateVM model)
        {
            var profession = await _professionService.GetByIdAsync(id);

            if (!ModelState.IsValid) return NotFound();

            await _professionService.UpdateAsync(profession.Id, model);
            return RedirectToAction("Index");
        }
    }
}
