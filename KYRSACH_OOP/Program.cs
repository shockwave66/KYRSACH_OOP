using KYRSACH_OOP.UI;
using KYRSACH_OOP.DAL;
using KYRSACH_OOP.BLL;
using System;
using System.Text;
using RpgGame.DAL;

namespace KYRSACH_OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var dbContext = new DbContext();
            IUserRepository userRepository = new UserRepository(dbContext);
            ILocationRepository locationRepository = new LocationRepository(dbContext);
            IAuthService authService = new AuthService(userRepository);

            IGameService gameService = new GameService(dbContext, locationRepository);

            ConsoleMenu menu = new ConsoleMenu(authService, gameService);

            menu.ShowMainMenu();
        }
    }
}