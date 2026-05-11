namespace XpensitAPI.Models
{
    public class PersonalExpense
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public string Category { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}