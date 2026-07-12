using projectt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.DAL.Interface
{
    public interface IGift
    {
        Task<List<Gift>> GetAll(); // פונקציה חדשה להבאת הכל
        Task<List<Gift>> Get(string? name = null, string? donorName = null, int? minPurchasers = null);
        Task<Gift> GetById(int id);
        Task Delete(int id);
        Task Add(Gift gift);
        Task Update(Gift gift);
    }
}