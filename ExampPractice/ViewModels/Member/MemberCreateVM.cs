using System.ComponentModel.DataAnnotations;

namespace ExampPractice.ViewModels.Member
{
    public class MemberCreateVM
    {
        [Required,MaxLength(128)]
        public string FullName { get; set; } = string.Empty;
        [Required]

        public IFormFile Image { get; set; }
        [Required, MaxLength(512)]

        public string Description { get; set; } = string.Empty;
        [Required]

        public int ProfessionId { get; set; }
    }
}
