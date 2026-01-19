namespace ExampPractice.ViewModels.Member
{
    public class MemberVM
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public DateTime CreatedAt  { get; set; }
    }
}
