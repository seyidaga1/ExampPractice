using ExampPractice.ViewModels.Member;

namespace ExampPractice.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberUIVM>> GetAllAsync();
        Task<IEnumerable<MemberVM>> GetAllAdminAsync();

        Task<MemberDetailVM> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task CreateAsync(MemberCreateVM model);
        
    }
}
