using ExampPractice.Models;
using ExampPractice.ViewModels.Profession;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExampPractice.Services.Interfaces
{
    public interface IProfessionService
    {
        Task<IEnumerable<ProfessionUIVM>> GetAllAsync();
        Task<IEnumerable<ProfessionVM>> GetAllAdminAsync();
        Task<ProfessionDetailVM> GetByIdAsync(int id);

        Task DeleteAsync(int id);

        Task CreateAsync(ProfessionCreateVM model);

        Task UpdateAsync(int id, ProfessionUpdateVM model);

        Task<SelectList> GetAllSelectedItems();
    }
}
