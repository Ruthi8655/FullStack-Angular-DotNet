using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using projectt.BLL.Interfaces;
using projectt.DAL.Interface;
using projectt.Models;

namespace projectt.BLL
{
    public class DonorService : IDonorService
    {
        private readonly IDonorDal _donorDal;

        //Ctor
        public DonorService(IDonorDal donorDal)
        {
            _donorDal = donorDal ?? throw new ArgumentNullException(nameof(donorDal));
        }

        //Add
        public async Task Add(Donor donor)
        {
            await _donorDal.Add(donor);
        }

        //Delete
        public async Task Delete(int Id)
        {
            await _donorDal.Delete(Id);
        }

        //Get
        public async Task<List<Donor>> Get()
        {
            return await _donorDal.Get();
        }

        //GetById
        public async Task<Donor?> GetById(int Id)
        {
            return await _donorDal.GetById(Id);
        }

        //Update
        public async Task Update(Donor donor)
        {
            await _donorDal.Update(donor);
        }
    }
}
