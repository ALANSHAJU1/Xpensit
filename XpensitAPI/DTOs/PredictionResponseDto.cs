namespace XpensitAPI.DTOs
{
    public class PredictionResponseDto
    {
        public bool Success { get; set; }

        public double PredictedAmount { get; set; }

        public string? Message { get; set; }
    }
}