namespace XpensitAPI.Models
{
    public class GroupExpense
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public int PaidBy { get; set; }
    public decimal Amount { get; set; }

    public string Description { get; set; }

    public string Category { get; set; }   

    public DateTime CreatedAt { get; set; }
}
}