using Microsoft.EntityFrameworkCore;
using projectt.DAL.Interface;
using projectt.Models;
using System;

namespace projectt.DAL
{
    public class UserDal : IUserDal
    {
        private readonly SaleContext SaleContext;

        //Ctor
        public UserDal(SaleContext SaleContext)
        {
            this.SaleContext = SaleContext;
        }

        //Add
        public async Task<User> Add(User buyer)
        {
            var res = SaleContext.Users.Add(buyer);
            await SaleContext.SaveChangesAsync();
            return res.Entity;
        }

        //Get
        public async Task<List<User>> Get()
        {
            return await SaleContext.Users.ToListAsync();
        }

        //GetById
        public async Task<User?> GetById(int id)
        {
            return await SaleContext.Users.Where(b => b.Id == id).FirstOrDefaultAsync();
        }

        //Update
        public async Task<User> Update(User user)
        {
            var res = SaleContext.Users.Update(user);
            await SaleContext.SaveChangesAsync();
            return res.Entity;
        }

        //Delete
        public async Task Delete(int id)
        {
            var b = await SaleContext.Users.Where(b => b.Id == id).FirstOrDefaultAsync();
            if (b == null)
                throw new KeyNotFoundException();
            SaleContext.Users.Remove(b);
            await SaleContext.SaveChangesAsync();
        }
    }
}
