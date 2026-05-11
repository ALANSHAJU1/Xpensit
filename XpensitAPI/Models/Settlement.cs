namespace XpensitAPI.Models
{
    public class Settlement
    {
        public int Id { get; set; }

        public int GroupId { get; set; }

        public int FromUser { get; set; }

        public int ToUser { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}