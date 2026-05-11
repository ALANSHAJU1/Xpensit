namespace XpensitAPI.Models
{
    public class ItemizedItem
    {
        public int Id { get; set; }

        public int ExpenseId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }
        public string Category { get; set; }
    }
}