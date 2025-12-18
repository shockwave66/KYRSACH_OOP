using KYRSACH_OOP.DAL;
using KYRSACH_OOP.Entities;

namespace KYRSACH_OOP.BLL
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        public AuthService(IUserRepository repo) => _repo = repo;

        public string Register(string login, string password)
        {
            if (_repo.GetByLogin(login) != null)
                return "Помилка: Користувач вже існує!";
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return "Помилка: Логін або пароль не можуть бути пустими.";

            _repo.Add(new UserEntity { Login = login, Password = password });
            return "Реєстрація успішна";
        }

        public UserEntity Login(string login, string password)
        {
            var user = _repo.GetByLogin(login);
            if (user != null && user.Password == password)
            {
                return user;
            }
            return null;
        }
    }
}