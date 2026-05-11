using XpensitAPI.DTOs;
using XpensitAPI.Models;
using XpensitAPI.Repositories;
using XpensitAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace XpensitAPI.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repo;
        private readonly AppDbContext _context;

        public ExpenseService(IExpenseRepository repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public void AddExpense(int userId, AddExpenseDto dto)
        {
            var expense = new PersonalExpense
            {
                UserId = userId,
                Amount = dto.Amount,
                Category = dto.Category,
                CreatedAt = DateTime.Now
            };

            _repo.Add(expense);
            _repo.Save();
        }

        public List<PersonalExpense> GetUserExpenses(int userId)
        {
            return _repo.GetByUserId(userId);
        }

        public async Task<bool> DeleteExpenseAsync(int expenseId, int userId)
        {
            var expense = await _context.PersonalExpenses
                .FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);

            if (expense == null)
                return false;

            _context.PersonalExpenses.Remove(expense);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}