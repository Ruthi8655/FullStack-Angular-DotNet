using System;
using System.Collections.Generic;
using System.Linq; 
using System.Threading.Tasks;
using projectt.BLL.Interfaces;
using projectt.DAL.Interface;
using projectt.Models;

namespace projectt.BLL
{
    public class UserService : IUserService
    {
        private readonly IUserDal _userDal;

        public UserService(IUserDal userDal)
        {
            _userDal = userDal ?? throw new ArgumentNullException(nameof(userDal));
        }


        public async Task<List<User>> Get() => await _userDal.Get();
        public async Task<User?> GetById(int id) => await _userDal.GetById(id);
        public async Task<User> Add(User user) => await _userDal.Add(user);
        public async Task Delete(int id) => await _userDal.Delete(id);
        public async Task<User> Update(int id, User user) => await _userDal.Update(user);
    }
}