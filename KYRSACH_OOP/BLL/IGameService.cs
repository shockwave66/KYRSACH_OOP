using KYRSACH_OOP.Domain;
using KYRSACH_OOP.Entities;
using System.Collections.Generic;

namespace KYRSACH_OOP.BLL
{
    public interface IGameService
    {
        string MoveHero(Hero hero, int newLocationId);
        LocationEntity GetCurrentLocation(Hero hero);
        Enemy CreateEnemyForLocation(int locationId);
        string ProcessRound(Hero hero, Enemy enemy, string action);
        Item GenerateLoot(Enemy enemy);
        void SaveResult(UserEntity user, string result);
        string PrayAtChurch(Hero hero);
        IEnumerable<LocationEntity> GetAllLocations();
    }
}