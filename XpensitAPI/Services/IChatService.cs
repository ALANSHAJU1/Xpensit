namespace XpensitAPI.Services.Interfaces
{
    public interface IChatService
    {
        Task<string> SendMessageAsync(
            int userId,
            string message
        );
    }
}