namespace XpensitAPI.DTOs
{
    public class PredictionRequestDto
    {
        public int UserId { get; set; }

        public string Category { get; set; } = string.Empty;

        public double PrevAmount { get; set; }

        public double RollingAvg { get; set; }

        public int Frequency { get; set; }
    }
}