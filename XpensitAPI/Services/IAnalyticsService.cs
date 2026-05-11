namespace XpensitAPI.Services
{
    public interface IAnalyticsService
    {
        decimal GetTotalExpense(int userId);
        Dictionary<string, decimal> GetCategoryBreakdown(int userId);
        Dictionary<string, decimal> GetMonthlyExpenses(int userId);
    }
}