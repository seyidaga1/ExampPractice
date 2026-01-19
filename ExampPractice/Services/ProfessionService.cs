using ExampPractice.Data;
using ExampPractice.Services.Interfaces;
using ExampPractice.ViewModels.Profession;
using Microsoft.EntityFrameworkCore;

namespace ExampPractice.Services
{
    public class ProfessionService :IProfessionService
    {
        private readonly AppDbContext _context;

        public ProfessionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProfessionDetailVM> GetByIdAsync(int id)
        {
            var profession = await _context.Professions.FindAsync(id);

            if (profession is null)
            {
                return new();
            }

            return new ProfessionDetailVM
            {
                Id = profession.Id,
                Name = profession.Name,
                CreatedAt = profession.CreatedAt
            };


        }

        public async Task<IEnumerable<ProfessionVM>> GetAllAdminAsync()
        {
            var professions = await _context.Professions.Select(p => new ProfessionVM
            {
                Id = p.Id,
                Name = p.Name
            }).ToListAsync();

            return professions;
        }

        public async Task<IEnumerable<ProfessionUIVM>> GetAllAsync()
        {
            var professions = await _context.Professions.Select(p => new ProfessionUIVM
            {
                Name = p.Name
            }).ToListAsync();

            return (professions);
        }

        public async Task DeleteAsync(int id)
        {
            var profession = await _context.Professions.FindAsync(id);

            _context.Remove(profession);
            await _context.SaveChangesAsync();

        }
    }
}
