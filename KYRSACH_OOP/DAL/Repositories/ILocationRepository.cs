using KYRSACH_OOP.Entities;
using System.Collections.Generic;

namespace KYRSACH_OOP.DAL
{
    public interface ILocationRepository
    {
        IEnumerable<LocationEntity> GetAll();
        LocationEntity GetById(int id);
    }
}