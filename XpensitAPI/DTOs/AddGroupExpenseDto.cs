namespace XpensitAPI.DTOs
{
    public class SplitDetail
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
    }
    public class AddGroupExpenseDto
    {
        public decimal Amount { get; set; }

        public string Description { get; set; }
        public string Category { get; set; }
        public List<int>? ParticipantIds { get; set; }
        public List<SplitDetail>? Splits { get; set; }
    }
}