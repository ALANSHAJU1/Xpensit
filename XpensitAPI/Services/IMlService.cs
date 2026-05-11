using XpensitAPI.DTOs;

namespace XpensitAPI.Services
{
    public interface IMlService
    {
        Task<PredictionResponseDto?> PredictExpenseAsync(PredictionRequestDto request );
    }
}