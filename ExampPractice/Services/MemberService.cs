using ExampPractice.Data;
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
    }
}
