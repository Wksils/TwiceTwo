using Microsoft.EntityFrameworkCore;
using TwiceTwo.Models.Abstractions;

namespace TwiceTwo.Models.Services
{
    public class ActivityParticipantService : AbstractionService, ICommonService<ActivityParticipant, int>
    {
        private readonly TwiceTwoContext db;
        public ActivityParticipantService(TwiceTwoContext db)
        {
            this.db = db;
        }
        public bool Create(ActivityParticipant model)
        {
            bool result = DoAction(() =>
            {
                db.ActivityParticipants.Add(model);
                db.SaveChanges();
            });
            return result;
        }

        public bool Delete(int id)
        {
            bool result = DoAction(() =>
            {
                ActivityParticipant activity = db.ActivityParticipants.FirstOrDefault(p => p.ActivityId == id)!;
                db.ActivityParticipants.Remove(activity);
                db.SaveChanges();
            });
            return result;
        }

        public async Task<ActivityParticipant> Get(int id)
        {
            var res = await db.ActivityParticipants.FirstOrDefaultAsync(p => p.ActivityId == id);
            return res!;
        }

        public async Task<IEnumerable<ActivityParticipant>> GetAll()
        {
            return await db.ActivityParticipants.ToListAsync();
        }

        public bool Update(int id, ActivityParticipant model)
        {
            bool result = DoAction(() =>
            {
                ActivityParticipant activity = db.ActivityParticipants.FirstOrDefault(p => p.ActivityId == id)!;
                activity.JoinedAt = model.JoinedAt;
                db.ActivityParticipants.Update(activity);
                db.SaveChanges();
            });
            return result;
        }
    }
}
}
