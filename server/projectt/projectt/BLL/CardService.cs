using projectt.BLL.Interfaces;
using projectt.DAL.Interface;
using projectt.Models;
using projectt.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectt.BLL
{
    public class CardService : ICardService
    {
        private readonly ICardDal _cardDal;

        public CardService(ICardDal cardDal)
        {
            _cardDal = cardDal;
        }

        public async Task<List<CardDTO>> Get()
        {
            var cards = await _cardDal.Get();
            return cards.Select(c => new CardDTO
            {
                Id = c.Id,
                UserId = c.UserId,
                GiftId = c.GiftId,
                IsDraft = c.IsDraft,
                GiftName = c.Gift?.Name,
                Price = c.Gift?.Price ?? 0
            }).ToList();
        }
       // 2. GetUserDrafts – צפייה בסל הקניות
        public async Task<List<CardDTO>> GetUserDrafts(int userId)
        {
            var drafts = await _cardDal.GetUserDrafts(userId);
            return drafts.Select(d => new CardDTO
            {
                Id = d.Id,
                UserId = d.UserId,
                GiftId = d.GiftId,
                IsDraft = d.IsDraft,
                GiftName = d.Gift?.Name ?? "כרטיס הגרלה",
                Price = d.Gift?.Price ?? 0
            }).ToList();
        }

        public async Task<Card> GetById(int id) => await _cardDal.GetById(id);

        public async Task<bool> DeleteCard(int id)
        {
            try
            {
                await _cardDal.Delete(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task Add(Card card) => await _cardDal.Add(card);
        public async Task Update(Card card) => await _cardDal.Update(card);
        //1. AddCardsRange – הוספה לסל הקניות
        public async Task AddCardsRange(List<CardDTO> cardsDto)
        {
            var cards = cardsDto.Select(dto => new Card
            {
                UserId = dto.UserId,
                GiftId = dto.GiftId,
                IsDraft = true
            }).ToList();

            foreach (var card in cards)
            {
                await _cardDal.Add(card);
            }
        }
        //3. ConfirmPurchase – סגירת עסקה (תשלום)
        public async Task ConfirmPurchase(int userId)
        {
            var drafts = await _cardDal.GetUserDrafts(userId);
            foreach (var card in drafts)
            {
                card.IsDraft = false;
            }
            await _cardDal.UpdateRange(drafts);
        }
    }
}