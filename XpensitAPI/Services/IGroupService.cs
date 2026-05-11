using XpensitAPI.DTOs;
using XpensitAPI.Models;

namespace XpensitAPI.Services
{
    public interface IGroupService
    {
        void CreateGroup(int userId, CreateGroupDto dto);
        List<Group> GetUserGroups(int userId);
        List<object> GetGroupMembers(int groupId);
        List<object> GetGroupBalances(int groupId);
        List<object> GetSettlementHistory(int groupId);
        List<object> GetItemizedExpenses(int groupId);
        List<object> GetGroupExpenses(int groupId);
        string AddMember(int groupId, string email);
        string DeleteGroup(int groupId, int userId);
        string Settle(int groupId, int fromUserId, SettleDto dto);
        string AddGroupExpense(int groupId, int userId, AddGroupExpenseDto dto);
        string AddItemizedExpense(int groupId, int userId, AddItemizedExpenseDto dto);
    }
}