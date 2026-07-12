using projectt.DAL.Interface;
using projectt.Models;
using System;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Threading.Tasks;
using projectt.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace projectt.DAL
{
    public class DonorDal : IDonorDal
    {
        private readonly SaleContext context;

        //Ctor
        public DonorDal(SaleContext context)
        {
            this.context = context;
        }

        //Add
        public async Task Add(Donor donor)
        {
            context.Donors.Add(donor);
            await context.SaveChangesAsync();
        }

        //Delete
        public async Task Delete(int id)
        {
            var d = await context.Donors.Where(d => d.Id == id).FirstOrDefaultAsync();
            if (d == null)
                throw new KeyNotFoundException();
            context.Donors.Remove(d);
            await context.SaveChangesAsync();
        }

        //Get
        public async Task<List<Donor>> Get()
        {
            return await context.Donors.ToListAsync();
        }

        //GetById
        public async Task<Donor> GetById(int id)
        {
            return await context.Donors.Where(d => d.Id == id).FirstOrDefaultAsync();

        }

        //Update
        public async Task Update(Donor donor)
        {
            var existingDonor = await context.Donors.FindAsync(donor.Id);
            if (existingDonor == null) throw new KeyNotFoundException();

            existingDonor.FirstName = donor.FirstName;
            existingDonor.LastName = donor.LastName;
            existingDonor.Email = donor.Email;
            existingDonor.Phone = donor.Phone;
            existingDonor.LogoURL = donor.LogoURL; 

            await context.SaveChangesAsync();
        }

    }
}
