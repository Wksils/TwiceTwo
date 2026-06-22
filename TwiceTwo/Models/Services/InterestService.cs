using Microsoft.EntityFrameworkCore;
using TwiceTwo.Models.Abstractions;

namespace TwiceTwo.Models.Services
{
    public class InterestService : AbstractionService, ICommonService<Interest, int>
    {
        private readonly TwiceTwoContext db;

        public InterestService(TwiceTwoContext db)
        {
            this.db = db;
        }

        public bool Create(Interest model)
        {
            bool result = DoAction(() =>
            {
                db.Interests.Add(model);
                db.SaveChanges();
            });
            return result;
        }

        public bool Delete(int id)
        {
            bool result = DoAction(() =>
            {
                Interest interest = db.Interests.FirstOrDefault(p => p.InterestId == id)!;
                db.Interests.Remove(interest);
                db.SaveChanges();
            });
            return result;
        }

        public async Task<Interest> Get(int id)
        {
            var res = await db.Interests.FirstOrDefaultAsync(p => p.InterestId == id);
            return res!;
        }

        public async Task<IEnumerable<Interest>> GetAll()
        {
            return await db.Interests.ToListAsync();
        }

        public bool Update(int id, Interest model)
        {
            bool result = DoAction(() =>
            {
                Interest interest = db.Interests.FirstOrDefault(p => p.InterestId == id)!;
                interest.Name = model.Name;
                db.Interests.Update(interest);
                db.SaveChanges();
            });
            return result;
        }
    }
}
