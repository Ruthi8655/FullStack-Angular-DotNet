using AutoMapper;
using projectt.BLL.Interfaces;
using projectt.DAL;
using projectt.DAL.Interface;
using projectt.DTO;
using projectt.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectt.BLL
{
    public class GiftService : IGiftService
    {
        private readonly IGift _giftDal;
        private readonly ICardDal _cardDal;
        private readonly IMapper _mapper;

        public GiftService(IGift giftDal, ICardDal cardDal, IMapper mapper)
        {
            _giftDal = giftDal;
            _cardDal = cardDal;
            _mapper = mapper;
        }

        public async Task<List<GiftDTO>> GetAll()
        {
            var gifts = await _giftDal.GetAll();
            return MapToDto(gifts);
        }
//סינון
        public async Task<List<GiftDTO>> Get(string? name = null, string? donorName = null, int? minPurchasers = null)
        {
            var gifts = await _giftDal.Get(name, donorName, minPurchasers);
            return MapToDto(gifts);
        }
        //המרה-מGTIFT ל GIF
        private List<GiftDTO> MapToDto(List<Gift> gifts)
        {
            return gifts.Select(g => new GiftDTO
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                Price = g.Price,
                Caregory = g.Caregory,
                DonorId = g.DonorId,
                DonorName = g.Donor != null ? $"{g.Donor.FirstName} {g.Donor.LastName}" : "תורם לא ידוע",
                ImageURL = g.ImageURL,
                PurchasersCount = g.Cards?.Count ?? 0
            }).ToList();
        }

        public async Task Add(GiftDTO giftDto) => await _giftDal.Add(_mapper.Map<Gift>(giftDto));

        public async Task Update(GiftDTO giftDto) => await _giftDal.Update(_mapper.Map<Gift>(giftDto));

        public async Task Delete(int id) => await _giftDal.Delete(id);

        public async Task<Gift> GetById(int id) => await _giftDal.GetById(id) ?? throw new KeyNotFoundException();
        //ההגרלה
        public async Task<User> RunDraw(int giftId)
        {
            var gift = await _giftDal.GetById(giftId);
            if (gift == null) throw new Exception("מתנה לא נמצאה");
            if (gift.WinnerId != null) throw new Exception("כבר בוצעה הגרלה למתנה זו");

            var allCards = await _cardDal.Get();
            var giftCards = allCards.Where(c => c.GiftId == giftId).ToList();

            if (!giftCards.Any()) throw new Exception("אין רוכשים למתנה זו");

            var winningCard = giftCards[new Random().Next(giftCards.Count)];
            var winner = winningCard.User;

            if (winner == null) throw new Exception("פרטי הזוכה לא נטענו כראוי");

            gift.WinnerId = winner.Id;
            await _giftDal.Update(gift);

            return winner;
        }
    }
}