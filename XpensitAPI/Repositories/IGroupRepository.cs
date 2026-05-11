using XpensitAPI.Models;

namespace XpensitAPI.Repositories
{
    public interface IGroupRepository
    {
        void AddGroup(Group group);
        void AddMember(GroupMember member);
        List<Group> GetUserGroups(int userId);
        List<GroupMember> GetGroupMembers(int groupId);
        void DeleteGroup(int groupId);
        void Save();
    }
}