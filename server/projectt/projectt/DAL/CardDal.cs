using Microsoft.EntityFrameworkCore;
using projectt.DAL.Interface;
using projectt.Models;

namespace projectt.DAL
{
    public class CardDal : ICardDal
    {
        private readonly SaleContext context;
        public CardDal(SaleContext context) => this.context = context;

        public async Task<List<Card>> GetUserDrafts(int userId)
        {
            return await context.Cards
                .Include(c => c.Gift) // קריטי להצגת השם והמחיר!
                .Where(c => c.UserId == userId && c.IsDraft)
                .ToListAsync();
        }

        public async Task Delete(int id)
        {
            var card = await context.Cards.FindAsync(id);
            if (card != null)
            {
                context.Cards.Remove(card);
                await context.SaveChangesAsync();
            }
        }

        public async Task Add(Card card) { context.Cards.Add(card); await context.SaveChangesAsync(); }
        public async Task UpdateRange(List<Card> cards) { context.Cards.UpdateRange(cards); await context.SaveChangesAsync(); }
        public async Task<List<Card>> Get()
        {
            return await context.Cards
                .Include(c => c.Gift)
                .Include(c => c.User)
                .Where(c => !c.IsDraft) 
                .ToListAsync();
        }
        public async Task<Card> GetById(int id) => await context.Cards.Include(c => c.Gift).FirstOrDefaultAsync(c => c.Id == id);
        public async Task Update(Card card) { context.Cards.Update(card); await context.SaveChangesAsync(); }
    }
}