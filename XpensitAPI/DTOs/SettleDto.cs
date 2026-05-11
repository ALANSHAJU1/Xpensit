namespace XpensitAPI.DTOs
{
    public class SettleDto
    {
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public decimal Amount { get; set; }
    }
}