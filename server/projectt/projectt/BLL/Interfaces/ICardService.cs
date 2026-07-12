using projectt.DTO;
using projectt.Models;

namespace projectt.BLL.Interfaces
{
    public interface ICardService
    {
        Task<List<CardDTO>> Get();
        Task<List<CardDTO>> GetUserDrafts(int userId);
        Task<Card> GetById(int id);
        Task Add(Card card);
        Task Update(Card card);
        Task AddCardsRange(List<CardDTO> cardsDto);
        Task ConfirmPurchase(int userId);

        // הפונקציה שחייבת להופיע כאן כדי שהקוד יתקמפל
        Task<bool> DeleteCard(int id);
    }
}