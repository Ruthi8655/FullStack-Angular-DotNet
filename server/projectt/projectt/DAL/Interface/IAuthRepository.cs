using projectt.Models;

namespace projectt.DAL.Interface
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<string> AddUser(User user);
    }
}