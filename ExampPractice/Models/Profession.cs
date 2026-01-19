using ExampPractice.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ExampPractice.Models
{
    public class Profession:BaseEntity
    {
        [Required, MaxLength(128)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Member> Members { get; set; }
    }
}
