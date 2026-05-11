using XpensitAPI.Models;

namespace XpensitAPI.Repositories
{
    public interface IExpenseRepository
    {
        void Add(PersonalExpense expense);
        List<PersonalExpense> GetByUserId(int userId);
        void Save();
    }
}