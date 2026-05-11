using Microsoft.EntityFrameworkCore;
using XpensitAPI.Models;

namespace XpensitAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GroupMember>()
                .HasIndex(g => new { g.GroupId, g.UserId })
                .IsUnique();
        }
        public DbSet<User> Users { get; set; }
        public DbSet<PersonalExpense> PersonalExpenses { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<GroupExpense> GroupExpenses { get; set; }
        public DbSet<ExpenseSplit> ExpenseSplits { get; set; }
        public DbSet<Settlement> Settlements { get; set; }
        public DbSet<ItemizedItem> ItemizedItems { get; set; }
        public DbSet<ItemClaim> ItemClaims { get; set; }
        public DbSet<OtpEntry> Otps { get; set; }
    }
}