namespace XpensitAPI.DTOs
{
    public class ItemDto
    {
        public string Name { get; set; }

        public decimal Price { get; set; }
        public string Category { get; set; }

        public List<int> UserIds { get; set; }
    }
}