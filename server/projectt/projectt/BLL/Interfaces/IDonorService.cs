using projectt.Models;

namespace projectt.BLL.Interfaces
{
    public interface IDonorService
    {
        public Task<List<Donor>> Get();
        public Task<Donor> GetById(int id);
        public Task Delete(int id);
        public Task Add(Donor donor);
        public Task Update(Donor donor);
    }
}
