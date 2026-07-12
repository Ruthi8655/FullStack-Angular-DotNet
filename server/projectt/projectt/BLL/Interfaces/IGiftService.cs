using projectt.DTO;
using projectt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.BLL.Interfaces
{
    public interface IGiftService
    {
        Task<List<GiftDTO>> GetAll(); // להביא הכל
        Task<List<GiftDTO>> Get(string? name = null, string? donorName = null, int? minPurchasers = null); // סינון
        Task<Gift> GetById(int id);
        Task Delete(int id);
        Task Add(GiftDTO gift);
        Task Update(GiftDTO gift);
        Task<User> RunDraw(int giftId);
    }
}