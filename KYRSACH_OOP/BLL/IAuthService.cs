using KYRSACH_OOP.Entities;

namespace KYRSACH_OOP.BLL
{
    public interface IAuthService
    {
        string Register(string login, string password);
        UserEntity Login(string login, string password);
    }
}