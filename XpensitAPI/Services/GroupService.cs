using XpensitAPI.Data;
using XpensitAPI.DTOs;
using XpensitAPI.Models;
using XpensitAPI.Repositories;

namespace XpensitAPI.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _repo;
        private readonly AppDbContext _context;

        public GroupService(IGroupRepository repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public void CreateGroup(int userId, CreateGroupDto dto)
        {
            var group = new Group
            {
                Name = dto.Name,
                CreatedBy = userId,
                CreatedAt = DateTime.Now
            };

            _repo.AddGroup(group);
            _repo.Save();

            _repo.AddMember(new GroupMember
            {
                GroupId = group.Id,
                UserId = userId,
                Role = "Admin"
            });

            _repo.Save();
        }

        public List<Group> GetUserGroups(int userId)
        {
            return _repo.GetUserGroups(userId);
        }

        public string AddMember(int groupId, string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return "User not found";

            var exists = _context.GroupMembers
                .Any(m => m.GroupId == groupId && m.UserId == user.Id);

            if (exists)
                return "User already in group";

            _repo.AddMember(new GroupMember
            {
                GroupId = groupId,
                UserId = user.Id,
                Role = "Member"
            });

            _repo.Save();
            return "Member added";
        }

        public List<object> GetGroupMembers(int groupId)
        {
            var members = _repo.GetGroupMembers(groupId);

            var userMap = _context.Users
                .Where(u => members.Select(m => m.UserId).Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Email);

            return members.Select(m => new
            {
                m.UserId,
                m.Role,
                Email = userMap.ContainsKey(m.UserId) ? userMap[m.UserId] : "Unknown"
            }).ToList<object>();
        }

        public string DeleteGroup(int groupId, int userId)
        {
            var group = _context.Groups.FirstOrDefault(g => g.Id == groupId);

            if (group == null)
                return "Group not found";

            if (!_context.GroupMembers.Any(m => m.GroupId == groupId && m.UserId == userId))
                return "You are not part of this group";

            if (group.CreatedBy != userId)
                return "Only the group creator can delete this group";

            _repo.DeleteGroup(groupId);
            _repo.Save();

            return "Group deleted successfully";
        }

        // ================================
        // 🔥 ADD GROUP EXPENSE (ALL MODES)
        // ================================
        public string AddGroupExpense(int groupId, int userId, AddGroupExpenseDto dto)
        {
            // =========================================
            // VALIDATE USER IS GROUP MEMBER
            // =========================================
            var isMember = _context.GroupMembers
                .Any(m => m.GroupId == groupId && m.UserId == userId);

            if (!isMember)
                return "You are not part of this group";

            // =========================================
            // VALIDATE EXPENSE AMOUNT
            // =========================================
            if (dto.Amount <= 0)
                return "Expense amount must be greater than zero";

            // =========================================
            // FETCH GROUP MEMBERS
            // =========================================
            var groupMemberList = _context.GroupMembers
                .Where(m => m.GroupId == groupId)
                .Select(m => m.UserId)
                .ToList();

            // Fast lookup set
            var groupMemberIds = groupMemberList.ToHashSet();

            // =========================================
            // 🔥 UNEQUAL SPLIT VALIDATION
            // =========================================
            if (dto.Splits != null && dto.Splits.Count > 0)
            {
                // Duplicate users
                if (dto.Splits.GroupBy(s => s.UserId).Any(g => g.Count() > 1))
                    return "Duplicate users in split";

                // Invalid amounts
                if (dto.Splits.Any(s => s.Amount <= 0))
                    return "Split amounts must be positive";

                // Validate all users belong to group
                bool invalidUserExists = dto.Splits
                    .Any(s => !groupMemberIds.Contains(s.UserId));

                if (invalidUserExists)
                    return "One or more users are not members of this group";

                // Validate split total
                decimal totalSplit = dto.Splits.Sum(s => s.Amount);

                if (Math.Round(totalSplit, 2) != Math.Round(dto.Amount, 2))
                    return "Split total must equal expense amount";
            }

            // =========================================
            // 🔥 PARTICIPANT SPLIT VALIDATION
            // =========================================
            else if (dto.ParticipantIds != null && dto.ParticipantIds.Count > 0)
            {
                // Duplicate participants
                if (dto.ParticipantIds.Distinct().Count() != dto.ParticipantIds.Count)
                    return "Duplicate participants not allowed";

                // Validate all participants belong to group
                bool invalidParticipantExists = dto.ParticipantIds
                    .Any(id => !groupMemberIds.Contains(id));

                if (invalidParticipantExists)
                    return "One or more participants are not members of this group";
            }

            // =========================================
            // EMPTY PARTICIPANT VALIDATION
            // =========================================
            else if (dto.ParticipantIds != null && dto.ParticipantIds.Count == 0)
            {
                return "Participant list cannot be empty";
            }

            // =========================================
            // START DATABASE TRANSACTION
            // =========================================
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // =========================================
                // CREATE EXPENSE ONLY AFTER VALIDATION
                // =========================================
                var expense = new GroupExpense
                {
                    GroupId = groupId,
                    PaidBy = userId,
                    Amount = Math.Round(dto.Amount, 2),
                    Description = dto.Description,
                    Category = dto.Category,
                    CreatedAt = DateTime.Now
                };

                _context.GroupExpenses.Add(expense);
                _context.SaveChanges();

                // =========================================
                // 🔥 UNEQUAL SPLIT SAVE
                // =========================================
                if (dto.Splits != null && dto.Splits.Count > 0)
                {
                    foreach (var split in dto.Splits)
                    {
                        _context.ExpenseSplits.Add(new ExpenseSplit
                        {
                            ExpenseId = expense.Id,
                            UserId = split.UserId,
                            Amount = Math.Round(split.Amount, 2)
                        });
                    }
                }

                // =========================================
                // 🔥 PARTICIPANT SPLIT SAVE
                // =========================================
                else if (dto.ParticipantIds != null && dto.ParticipantIds.Count > 0)
                {
                    int count = dto.ParticipantIds.Count;

                    decimal splitAmount = Math.Round(dto.Amount / count, 2);

                    decimal totalAssigned = splitAmount * count;

                    decimal difference = dto.Amount - totalAssigned;

                    for (int i = 0; i < dto.ParticipantIds.Count; i++)
                    {
                        decimal amount = splitAmount;

                        if (i == dto.ParticipantIds.Count - 1)
                            amount += difference;

                        _context.ExpenseSplits.Add(new ExpenseSplit
                        {
                            ExpenseId = expense.Id,
                            UserId = dto.ParticipantIds[i],
                            Amount = Math.Round(amount, 2)
                        });
                    }
                }

                // =========================================
                // 🔥 EQUAL SPLIT
                // =========================================
                else
                {
                    int count = groupMemberList.Count;

                    if (count == 0)
                        return "No members in group";

                    decimal splitAmount = Math.Round(dto.Amount / count, 2);

                    decimal totalAssigned = splitAmount * count;

                    decimal difference = dto.Amount - totalAssigned;

                    for (int i = 0; i < groupMemberList.Count; i++)
                    {
                        decimal amount = splitAmount;

                        if (i == groupMemberList.Count - 1)
                            amount += difference;

                        _context.ExpenseSplits.Add(new ExpenseSplit
                        {
                            ExpenseId = expense.Id,
                            UserId = groupMemberList[i],
                            Amount = Math.Round(amount, 2)
                        });
                    }
                }

                // =========================================
                // FINAL SAVE
                // =========================================
                _context.SaveChanges();

                // =========================================
                // COMMIT TRANSACTION
                // =========================================
                transaction.Commit();

                return "Group expense added successfully";
            }
            catch (Exception)
            {
                // =========================================
                // ROLLBACK IF ERROR OCCURS
                // =========================================
                transaction.Rollback();

                return "An unexpected error occurred while adding expense";
            }
        }
        public List<object> GetGroupExpenses(int groupId)
        {
            var expenses = _context.GroupExpenses
                .Where(e => e.GroupId == groupId)
                .OrderByDescending(e => e.CreatedAt)
                .ToList();

            // Get users
            var userIds = expenses.Select(e => e.PaidBy).Distinct().ToList();

            var users = _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Name); // or Email

            var result = expenses.Select(e => new
            {
                e.Id,
                e.Description,
                e.Amount,
                e.CreatedAt,
                PaidBy = users.ContainsKey(e.PaidBy) ? users[e.PaidBy] : "Unknown"
            }).ToList<object>();

            return result;
        }

        // 🔥 CORE BALANCE ENGINE (single source of truth)
        private List<(int UserId, decimal Balance)> CalculateBalances(int groupId)
        {
            var expenses = _context.GroupExpenses.Where(e => e.GroupId == groupId).ToList();
            var splits = _context.ExpenseSplits
                .Where(s => expenses.Select(e => e.Id).Contains(s.ExpenseId))
                .ToList();
            var settlements = _context.Settlements.Where(s => s.GroupId == groupId).ToList();

            var members = _context.GroupMembers
                .Where(m => m.GroupId == groupId)
                .Select(m => m.UserId)
                .ToList();

            var balanceDict = members.ToDictionary(id => id, id => 0m);

            foreach (var exp in expenses)
                balanceDict[exp.PaidBy] += exp.Amount;

            foreach (var split in splits.Where(s => expenses.Select(e => e.Id).Contains(s.ExpenseId)))
                balanceDict[split.UserId] -= split.Amount;

            foreach (var s in settlements)
            {
                balanceDict[s.FromUser] += s.Amount;
                balanceDict[s.ToUser] -= s.Amount;
            }

            return balanceDict.Select(x => (x.Key, x.Value)).ToList();
        }

        public List<object> GetGroupBalances(int groupId)
        {
            var balances = CalculateBalances(groupId);

            var members = _context.GroupMembers
                .Where(m => m.GroupId == groupId)
                .Select(m => m.UserId)
                .ToList();

            var users = _context.Users
                .Where(u => members.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Name);

            var creditors = balances.Where(x => x.Balance > 0).ToList();
            var debtors = balances.Where(x => x.Balance < 0).ToList();

            var result = new List<object>();

            int i = 0, j = 0;

            while (i < debtors.Count && j < creditors.Count)
            {
                var debtor = debtors[i];
                var creditor = creditors[j];

                decimal amount = Math.Round(
                    Math.Min(-debtor.Balance, creditor.Balance), 2
                );

                result.Add(new
                {
                    FromUserId = debtor.UserId,
                    ToUserId = creditor.UserId,
                    From = users[debtor.UserId],
                    To = users[creditor.UserId],
                    Amount = amount
                });

                debtor.Balance += amount;
                creditor.Balance -= amount;

                if (Math.Abs(debtor.Balance) < 0.01m) debtor.Balance = 0;
                if (Math.Abs(creditor.Balance) < 0.01m) creditor.Balance = 0;

                if (debtor.Balance == 0) i++;
                if (creditor.Balance == 0) j++;
            }

            return result;
        }

        public string Settle(int groupId, int currentUserId, SettleDto dto)
        {
            if (dto.FromUserId == dto.ToUserId)
            {
                return "User cannot settle with themselves";
            }

            var isMember = _context.GroupMembers
                .Any(m => m.GroupId == groupId && m.UserId == currentUserId);

            if (!isMember)
                return "You are not part of this group";

            var balances = GetGroupBalancesRaw(groupId);

            var match = balances.FirstOrDefault(b =>
                b.FromUser == dto.FromUserId && b.ToUser == dto.ToUserId
            );

            if (match == default)
                return "No pending debt";

            if (dto.Amount > match.Amount)
                return $"You can only settle up to {match.Amount}";

            var settlement = new Settlement
            {
                GroupId = groupId,
                FromUser = dto.FromUserId,
                ToUser = dto.ToUserId,
                Amount = dto.Amount,
                CreatedAt = DateTime.Now
            };

            _context.Settlements.Add(settlement);
            _context.SaveChanges();

            return "Settlement successful";
        }

        public List<(int FromUser, int ToUser, decimal Amount)> GetGroupBalancesRaw(int groupId)
        {
            var balances = CalculateBalances(groupId);

            var creditors = balances.Where(x => x.Balance > 0).ToList();
            var debtors = balances.Where(x => x.Balance < 0).ToList();

            var result = new List<(int, int, decimal)>();

            int i = 0, j = 0;

            while (i < debtors.Count && j < creditors.Count)
            {
                var debtor = debtors[i];
                var creditor = creditors[j];

                decimal amount = Math.Round(
                    Math.Min(-debtor.Balance, creditor.Balance), 2
                );

                result.Add((debtor.UserId, creditor.UserId, amount));

                debtor.Balance += amount;
                creditor.Balance -= amount;

                if (Math.Abs(debtor.Balance) < 0.01m) debtor.Balance = 0;
                if (Math.Abs(creditor.Balance) < 0.01m) creditor.Balance = 0;

                if (debtor.Balance == 0) i++;
                if (creditor.Balance == 0) j++;
            }

            return result;
        }
        public List<object> GetSettlementHistory(int groupId)
        {
            // Get settlements for group
            var settlements = _context.Settlements
                .Where(s => s.GroupId == groupId)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            // Get involved user IDs
            var userIds = settlements
                .SelectMany(s => new[] { s.FromUser, s.ToUser })
                .Distinct()
                .ToList();

            // Fetch users once (optimization)
            var users = _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionary(u => u.Id, u => u.Email); // or Name

            // Map result
            var result = settlements.Select(s => new
            {
                From = users[s.FromUser],
                To = users[s.ToUser],
                Amount = Math.Round(s.Amount, 2),
                Date = s.CreatedAt
            }).ToList<object>();

            return result;
        }
        public string AddItemizedExpense(int groupId, int userId, AddItemizedExpenseDto dto)
        {
            var isMember = _context.GroupMembers
                .Any(m => m.GroupId == groupId && m.UserId == userId);

            if (!isMember)
                return "You are not part of this group";

            decimal totalAmount = dto.Items.Sum(i => i.Price);

            var expense = new GroupExpense
            {
                GroupId = groupId,
                PaidBy = userId,
                Amount = totalAmount,
                Description = dto.Description,
                Category = dto.Category,
                CreatedAt = DateTime.Now
            };

            _context.GroupExpenses.Add(expense);
            _context.SaveChanges();

            foreach (var item in dto.Items)
            {
                if (item.UserIds == null || item.UserIds.Count == 0)
                    return "Each item must have at least one participant";

                var itemEntity = new ItemizedItem
                {
                    ExpenseId = expense.Id,
                    Name = item.Name,
                    Price = item.Price,
                    Category = item.Category ?? dto.Category
                };

                _context.ItemizedItems.Add(itemEntity);
                _context.SaveChanges();

                int count = item.UserIds.Count;
                decimal splitAmount = Math.Round(item.Price / count, 2);

                decimal totalAssigned = splitAmount * count;
                decimal difference = item.Price - totalAssigned;

                for (int i = 0; i < item.UserIds.Count; i++)
                {
                    var userIdItem = item.UserIds[i];

                    var exists = _context.GroupMembers
                        .Any(m => m.GroupId == groupId && m.UserId == userIdItem);

                    if (!exists)
                        return $"User {userIdItem} not in group";

                    // Add claim
                    _context.ItemClaims.Add(new ItemClaim
                    {
                        ItemId = itemEntity.Id,
                        UserId = userIdItem
                    });

                    decimal amount = splitAmount;

                    if (i == item.UserIds.Count - 1)
                        amount += difference;

                    // Add split
                    _context.ExpenseSplits.Add(new ExpenseSplit
                    {
                        ExpenseId = expense.Id,
                        ItemId = itemEntity.Id,
                        UserId = userIdItem,
                        Amount = Math.Round(amount, 2)
                    });
                }
            }

            _context.SaveChanges();
            return "Itemized expense added successfully";
        }
        public List<object> GetItemizedExpenses(int groupId)
        {
            var expenses = _context.GroupExpenses
                .Where(e => e.GroupId == groupId)
                .OrderByDescending(e => e.CreatedAt)
                .ToList();

            var result = new List<object>();

            foreach (var expense in expenses)
            {
                var items = _context.ItemizedItems
                    .Where(i => i.ExpenseId == expense.Id)
                    .ToList();

                if (items.Count == 0)
                    continue; // skip non-itemized expenses

                var itemList = new List<object>();

                foreach (var item in items)
                {
                    var claims = _context.ItemClaims
                        .Where(c => c.ItemId == item.Id)
                        .Select(c => c.UserId)
                        .ToList();

                    var users = _context.Users
                        .Where(u => claims.Contains(u.Id))
                        .Select(u => u.Name)
                        .ToList();

                    itemList.Add(new
                    {
                        item.Name,
                        item.Price,
                        Participants = users
                    });
                }

                result.Add(new
                {
                    ExpenseId = expense.Id,
                    expense.Description,
                    Total = expense.Amount,
                    Items = itemList
                });
            }

            return result;
        }
    }
}