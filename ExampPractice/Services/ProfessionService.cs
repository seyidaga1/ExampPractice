using ExampPractice.Data;
using ExampPractice.Models;
using ExampPractice.Services.Interfaces;
using ExampPractice.ViewModels.Profession;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public async Task CreateAsync(ProfessionCreateVM model)
        {

            var profession = new Profession
            {
                Name = model.Name
            };

            _context.Professions.AddAsync(profession);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ProfessionUpdateVM model)
        {
            var profession = await _context.Professions.FindAsync(id);

            profession.Name = model.Name;

            _context.Professions.Update(profession);
            await _context.SaveChangesAsync();
        }

        public async Task<SelectList> GetAllSelectedItems()
        {
            var datas = await _context.Professions.Include(m=>m.Members).ToListAsync();

            return new SelectList(datas, "Id", "Name");
           
        }
    }
}
