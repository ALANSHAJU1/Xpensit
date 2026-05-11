using XpensitAPI.Data;
using XpensitAPI.Models;

namespace XpensitAPI.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext _context;

        public ExpenseRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(PersonalExpense expense)
        {
            _context.PersonalExpenses.Add(expense);
        }

        public List<PersonalExpense> GetByUserId(int userId)
        {
            return _context.PersonalExpenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}