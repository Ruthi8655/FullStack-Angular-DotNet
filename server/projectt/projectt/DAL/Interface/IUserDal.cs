using System.Collections.Generic;
using System.Threading.Tasks;
using projectt.Models;

namespace projectt.DAL.Interface
{
    public interface IUserDal
    {
        Task<List<User>> Get();
        Task<User?> GetById(int id);
        Task<User> Add(User user);
        Task Delete(int id);
        Task<User> Update(User user);
    }
}