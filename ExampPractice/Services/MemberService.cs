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
        private readonly IFileService _fileService;

        public MemberService(AppDbContext context,IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
            
        }

        public async Task CreateAsync(MemberCreateVM model)
        {
            var fileName = _fileService.GenerateUniqueFilename(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/images", fileName);
            await _fileService.UploadAsync(model.Image, path);

            Member member = new Member
            {
                FullName = model.FullName,
                Image = fileName,
                Description = model.Description,
                ProfessionId = model.ProfessionId

            };

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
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
