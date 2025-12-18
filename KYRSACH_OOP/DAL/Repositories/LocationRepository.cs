using KYRSACH_OOP.Entities;
using RpgGame.DAL;
using System.Collections.Generic;
using System.Linq;

namespace KYRSACH_OOP.DAL
{
    public class LocationRepository : ILocationRepository
    {
        private readonly DbContext _db;
        public LocationRepository(DbContext db) => _db = db;

        public IEnumerable<LocationEntity> GetAll() => _db.Locations.ToList();

        public LocationEntity GetById(int id) => _db.Locations.FirstOrDefault(l => l.Id == id);
    }
}
