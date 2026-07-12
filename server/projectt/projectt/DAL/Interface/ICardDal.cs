using projectt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.DAL.Interface
{
    public interface ICardDal
    {
        Task<List<Card>> Get();
        Task<Card> GetById(int id);
        Task Add(Card card);
        Task Update(Card card);
        Task Delete(int id);
        Task UpdateRange(List<Card> cards);
        Task<List<Card>> GetUserDrafts(int userId);
    }
}