using projectt.DAL.Interface;
using projectt.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectt.DAL
{
    public class GiftDal : IGift
    {
        private readonly SaleContext context;
        public GiftDal(SaleContext context) => this.context = context;

        public async Task<List<Gift>> GetAll()
        {
            return await context.Gifts
                .Include(g => g.Donor)
                .Include(g => g.Cards)
                .ToListAsync();
        }

        public async Task<List<Gift>> Get(string? name = null, string? donorName = null, int? minPurchasers = null)
        {
            var query = context.Gifts.Include(g => g.Donor).Include(g => g.Cards).AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(g => g.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(donorName))
                query = query.Where(g => g.Donor.FirstName.Contains(donorName) || g.Donor.LastName.Contains(donorName));

            if (minPurchasers.HasValue)
                query = query.Where(g => g.Cards.Count >= minPurchasers.Value);

            return await query.ToListAsync();
        }

        public async Task Add(Gift gift)
        {
            gift.Id = 0;
            context.Gifts.Add(gift);
            await context.SaveChangesAsync();
        }

        public async Task Update(Gift gift)
        {
            var trackedEntity = context.Gifts.Local.FirstOrDefault(g => g.Id == gift.Id);
            if (trackedEntity != null)
            {
                context.Entry(trackedEntity).State = EntityState.Detached;
            }

            context.Gifts.Update(gift);
            await context.SaveChangesAsync();
        }

        public async Task<Gift> GetById(int id) =>
            await context.Gifts.AsNoTracking()
            .Include(g => g.Donor)
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(c => c.Id == id);

        public async Task Delete(int id)
        {
            var g = await context.Gifts.FindAsync(id);
            if (g != null) { context.Gifts.Remove(g); await context.SaveChangesAsync(); }
        }
    }
}