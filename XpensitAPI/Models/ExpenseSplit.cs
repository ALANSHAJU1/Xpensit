namespace XpensitAPI.Models
{
    public class ExpenseSplit
    {
        public int Id { get; set; }

        public int ExpenseId { get; set; }

        public int UserId { get; set; }

        public int? ItemId { get; set; }

        public decimal Amount { get; set; }
    }
}