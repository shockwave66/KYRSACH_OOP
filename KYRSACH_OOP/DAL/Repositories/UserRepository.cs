using KYRSACH_OOP.Entities;
using RpgGame.DAL;
using System.Linq;

namespace KYRSACH_OOP.DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _db;
        public UserRepository(DbContext db) => _db = db;

        public void Add(UserEntity user)
        {
            user.Id = _db.Users.Any() ? _db.Users.Max(u => u.Id) + 1 : 1;
            _db.Users.Add(user);
        }

        public UserEntity GetByLogin(string login) => _db.Users.FirstOrDefault(u => u.Login == login);
    }
}