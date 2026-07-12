using System.Collections.Generic;
using System.Threading.Tasks;
using projectt.Models;

namespace projectt.DAL.Interface
{
    public interface IDonorDal
    {
        Task<List<Donor>> Get();
        Task<Donor?> GetById(int id);
        Task Add(Donor donor);
        Task Delete(int id);
        Task Update(Donor donor);
    }
}