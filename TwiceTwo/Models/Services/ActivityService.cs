using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using TwiceTwo.Models.Abstractions;

namespace TwiceTwo.Models.Services
{
    public class ActivityService : AbstractionService, ICommonService<Activity, int>
    {
        private readonly TwiceTwoContext db;
        public ActivityService(TwiceTwoContext db)
        {
            this.db = db; 
        }
        public bool Create(Activity model)
        {
            bool result = DoAction(() =>
            {
                db.Activities.Add(model);
                db.SaveChanges();
            });
            return result;
        }

        public bool Delete(int id)
        {
            bool result = DoAction(() =>
            {
                Activity activity = db.Activities.FirstOrDefault(p => p.ActivityId == id)!;
                db.Activities.Remove(activity);
                db.SaveChanges();
            });
            return result;
        }

        public async Task<Activity> Get(int id)
        {
            var res = await db.Activities.FirstOrDefaultAsync(p => p.ActivityId == id);
            return res!;
        }

        public async Task<IEnumerable<Activity>> GetAll()
        {
            return await db.Activities.ToListAsync();
        }

        public bool Update(int id, Activity model)
        {
            bool result = DoAction(() =>
            {
                Activity activity = db.Activities.FirstOrDefault(p => p.ActivityId == id)!;
                activity.Title = model.Title;
                activity.Description = model.Description;
                activity.About = model.About;
                activity.OrganizerId = model.OrganizerId;
                activity.StartDate = model.StartDate;
                activity.Location = model.Location;
                activity.MaxParticipants = model.MaxParticipants;
                activity.AgeRestriction = model.AgeRestriction;
                activity.ImageUrl = model.ImageUrl;
                activity.CreatedAt = model.CreatedAt;
                db.Activities.Update(activity);
                db.SaveChanges();
            });
            return result;
        }
    }
}
