using XpensitAPI.DTOs;
using XpensitAPI.Models;

namespace XpensitAPI.Services
{
    public interface IExpenseService
    {
        void AddExpense(int userId, AddExpenseDto dto);
        List<PersonalExpense> GetUserExpenses(int userId);
        Task<bool> DeleteExpenseAsync(int expenseId, int userId);
    }
}