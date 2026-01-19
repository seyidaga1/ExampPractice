using System.ComponentModel.DataAnnotations;

namespace ExampPractice.ViewModels.Profession
{
    public class ProfessionUpdateVM
    {
        [Required,MaxLength(128)]
        public string Name { get; set; } = string.Empty;
    }
}
