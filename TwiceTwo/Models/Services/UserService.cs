using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TwiceTwo.Models.Abstractions;

namespace TwiceTwo.Models.Services
{
    public class UserService : AbstractionService, ICommonService<User, int>
    {
        private readonly TwiceTwoContext db;

        public UserService(TwiceTwoContext db)
        {
            this.db = db;
        }

        public bool Create(User model)
        {
            bool result = DoAction(() =>
            {
                db.Users.Add(model);
                db.SaveChanges();
            });
            return result;
        }

        public bool Delete(int id)
        {
            bool result = DoAction(() =>
            {
                User user = db.Users.FirstOrDefault(p => p.UserId == id)!;
                db.Users.Remove(user);
                db.SaveChanges();
            });
            return result;
        }

        public async Task<User> Get(int id)
        {
            var res = await db.Users.FirstOrDefaultAsync(p => p.UserId == id)!;
            return res!;
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await db.Users.ToListAsync();
        }

        public bool Update(int id, User model)
        {
            bool result = DoAction(() =>
            {
                User user = db.Users.FirstOrDefault(p => p.UserId == id)!;
                user.Username = model.Username;
                user.Email = model.Email;
                user.PasswordHash = model.PasswordHash;
                user.FirstName = model.FirstName;
                user.Age = model.Age;
                user.Gender = model.Gender;
                user.PhoneNumber = model.PhoneNumber;
                user.City = model.City;
                user.HasSubscription = model.HasSubscription;
                user.IsActive = model.IsActive;
                db.Users.Update(user);
                db.SaveChanges();  
            });
            return result;
        }
        public User GetUser(string login)
        {
            var user = db.Users.FirstOrDefault(p => p.Email == login);
            return user!;
        }
        public User GetUser(string login, string password)
        {
            var user = db.Users.FirstOrDefault(p => p.Email == login && p.PasswordHash == password);
            return user!;
        }
        public ClaimsIdentity GetIdentity(string username, string password)
        {
            User user = GetUser(username, password);
            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimsIdentity.DefaultNameClaimType,user.Email)
                };
                ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
                return claimsIdentity;
            }
            return null!;
        }
    }
}
