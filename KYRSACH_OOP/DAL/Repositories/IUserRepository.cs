using KYRSACH_OOP.Entities;

namespace KYRSACH_OOP.DAL
{
    public interface IUserRepository
    {
        void Add(UserEntity user);
        UserEntity GetByLogin(string login);
    }
}