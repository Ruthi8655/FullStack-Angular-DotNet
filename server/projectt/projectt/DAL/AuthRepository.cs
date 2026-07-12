using Microsoft.EntityFrameworkCore;
using projectt.DAL.Interface;
using projectt.Models;

namespace projectt.DAL
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SaleContext _context;

        public AuthRepository(SaleContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<string> AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return "User added successfully";
        }
    }
}