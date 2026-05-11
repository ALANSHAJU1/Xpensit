using XpensitAPI.Data;
using XpensitAPI.Models;

namespace XpensitAPI.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly AppDbContext _context;

        public GroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddGroup(Group group)
        {
            _context.Groups.Add(group);
        }

        public void AddMember(GroupMember member)
        {
            _context.GroupMembers.Add(member);
        }

        public List<Group> GetUserGroups(int userId)
        {
            var groupIds = _context.GroupMembers
                .Where(gm => gm.UserId == userId)
                .Select(gm => gm.GroupId);

            return _context.Groups
                .Where(g => groupIds.Contains(g.Id))
                .ToList();
        }
        public List<GroupMember> GetGroupMembers(int groupId)
        {
            return _context.GroupMembers
                .Where(gm => gm.GroupId == groupId)
                .ToList();
        }
        public void DeleteGroup(int groupId)
        {
            var group = _context.Groups.FirstOrDefault(g => g.Id == groupId);

            if (group != null)
            {
                var members = _context.GroupMembers
                    .Where(m => m.GroupId == groupId);

                _context.GroupMembers.RemoveRange(members);
                _context.Groups.Remove(group);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}