using ExampPractice.Data;
using ExampPractice.Models;
using ExampPractice.Services.Interfaces;
using ExampPractice.ViewModels.Member;
using Microsoft.EntityFrameworkCore;

namespace ExampPractice.Services
{
    public class MemberService : IMemberService
    {
        private readonly AppDbContext _context;

        public MemberService(AppDbContext context)
        {
            _context = context;
        }

        public Task CreateAsync(MemberCreateVM model)
        {
            
        }

        public async Task DeleteAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);

            _context.Remove(member);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<MemberVM>> GetAllAdminAsync()
        {
            var members = await _context.Members.Select(m => new MemberVM
            {
                Id = m.Id,
                FullName = m.FullName,
                Image = m.Image,
                CreatedAt = m.CreatedAt
            }).ToListAsync();

            return members;
        }

        public async Task<IEnumerable<MemberUIVM>> GetAllAsync()
        {
            var members = await _context.Members.Select(m => new MemberUIVM
            {
                FullName = m.FullName,
                Image = m.Image,
                Description = m.Description,
                Profession = m.Profession.Name
            }).ToListAsync();
            return members;
        }

        public async Task<MemberDetailVM> GetByIdAsync(int id)
        {
            var member = await _context.Members.Include(m => m.Profession).FirstOrDefaultAsync(m=>m.Id==id);

            return new MemberDetailVM
            {
                Id = member.Id,
                FullName = member.FullName,
                Image = member.Image,
                Description = member.Description,
                Profession = member.Profession.Name
            };

        }
    }
}
