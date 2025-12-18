using System.Collections.Generic;

namespace KYRSACH_OOP.Entities
{
    public class LocationEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSafeZone { get; set; }
        public Dictionary<string, int> EnemyChances { get; set; } = new Dictionary<string, int>();
    }
}