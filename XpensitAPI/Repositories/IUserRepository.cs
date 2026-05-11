using XpensitAPI.Models;

namespace XpensitAPI.Repositories
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        void Add(User user);
        void Save();
    }
}