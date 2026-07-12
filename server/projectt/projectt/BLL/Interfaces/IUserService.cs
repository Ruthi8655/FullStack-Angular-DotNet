using System.Collections.Generic;
using System.Threading.Tasks;
using projectt.Models;

namespace projectt.BLL.Interfaces
{
    public interface IUserService
    {
        Task<List<User>> Get();
        Task<User?> GetById(int id);
        Task<User> Add(User user);
        Task Delete(int id);
        Task<User> Update(int id, User user);
        //Task<User?> Login(string email, string password);
        //Task<User> Register(User user);
    }
}