using XpensitAPI.Data;

namespace XpensitAPI.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ TOTAL EXPENSE (Personal + Group Split)
        public decimal GetTotalExpense(int userId)
        {
            var personal = _context.PersonalExpenses
                .Where(e => e.UserId == userId)
                .Select(e => (decimal?)e.Amount)
                .Sum() ?? 0;

            var group = _context.ExpenseSplits
                .Where(s => s.UserId == userId)
                .Select(s => (decimal?)s.Amount)
                .Sum() ?? 0;

            return personal + group;
        }

        // CATEGORY BREAKDOWN (Personal + Group Split)
        public Dictionary<string, decimal> GetCategoryBreakdown(int userId)
        {
            // Personal (execute first)
            var personal = _context.PersonalExpenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => e.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(e => e.Amount)
                })
                .ToList(); // ✅ IMPORTANT

            // Group (execute first)
            var group = _context.ExpenseSplits
                .Where(s => s.UserId == userId)
                .Select(s => new
                {
                    Category = s.ItemId != null 
                        ? _context.ItemizedItems.Where(i => i.Id == s.ItemId).Select(i => i.Category).FirstOrDefault() 
                        : _context.GroupExpenses.Where(e => e.Id == s.ExpenseId).Select(e => e.Category).FirstOrDefault(),
                    s.Amount
                })
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToList(); // ✅ IMPORTANT

            // Combine in memory
            var result = personal.Concat(group)
                .GroupBy(x => x.Category ?? "Uncategorized")
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Total)
                );

            return result;
        }

        //  MONTHLY EXPENSES (Personal + Group Split)
        public Dictionary<string, decimal> GetMonthlyExpenses(int userId)
        {
            // Personal
            var personal = _context.PersonalExpenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => new { e.CreatedAt.Year, e.CreatedAt.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(e => e.Amount)
                });

            // Group
            var group = _context.ExpenseSplits
                .Where(s => s.UserId == userId)
                .Join(
                    _context.GroupExpenses,
                    s => s.ExpenseId,
                    e => e.Id,
                    (s, e) => new { e.CreatedAt, s.Amount }
                )
                .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(x => x.Amount)
                });

            // Combine (move to memory safely)
            var combined = personal.Concat(group).ToList();

            return combined
                .GroupBy(x => new { x.Year, x.Month })
                .ToDictionary(
                    g => $"{g.Key.Year}-{g.Key.Month:D2}",
                    g => g.Sum(x => x.Total)
                );
        }
    }
}