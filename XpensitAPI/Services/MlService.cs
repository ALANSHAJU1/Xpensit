using System.Text;
using System.Text.Json;
using XpensitAPI.DTOs;

namespace XpensitAPI.Services
{
    public class MlService : IMlService
    {
        private readonly HttpClient _httpClient;

        public MlService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PredictionResponseDto?> PredictExpenseAsync(
            PredictionRequestDto request
        )
        {
            var json = JsonSerializer.Serialize(
                request,
                new JsonSerializerOptions
                {
                     PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }
            );

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "predict",
                content
            );

            if (!response.IsSuccessStatusCode)
            {
                return new PredictionResponseDto
                {
                    Success = false,
                    Message = "ML service unavailable"
                };
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<PredictionResponseDto>(
                responseJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );
        }
    }
}