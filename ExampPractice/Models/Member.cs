using ExampPractice.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ExampPractice.Models
{
    public class Member:BaseEntity
    {
        [Required, MaxLength(128)]
        public string FullName { get; set; } = string.Empty;
        [Required]
        public string Image { get; set; } = string.Empty;
        [Required, MaxLength(512)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; }
    }
}
