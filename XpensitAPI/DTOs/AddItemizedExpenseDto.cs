namespace XpensitAPI.DTOs
{
    public class AddItemizedExpenseDto
    {
        public string Description { get; set; }

        public string Category { get; set; }
        public List<ItemDto> Items { get; set; }
        
    }
}