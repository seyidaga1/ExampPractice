using System.ComponentModel.DataAnnotations;

namespace ExampPractice.ViewModels.Profession
{
    public class ProfessionCreateVM
    {
        [Required, MaxLength(128)]
        public string Name { get; set; } = string.Empty;
    }
}
